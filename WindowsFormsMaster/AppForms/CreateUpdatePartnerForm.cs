using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsMaster.Exceptions;
using WindowsFormsMaster.Models;
using WindowsFormsMaster.Services;

namespace WindowsFormsMaster.AppForms
{
    public partial class CreateUpdatePartnerForm : ParentForm
    {
        Partner _partner;
        public CreateUpdatePartnerForm()
        {
            InitializeComponent();
            _partner = new Partner();
            UserExperienceManager.SetTitle(this, "Новый партнер");
            // Program.context.Partner.Add(_partner);

        }
        public CreateUpdatePartnerForm(Partner partner)
        {
            InitializeComponent();
            _partner = partner;
            UserExperienceManager.SetTitle(this,$"Изменить партнера: \"{ _partner.PartnerName}\""); 
        }
        private string GetSanitizedPhone()
        {
            // PKGH
            // Подготовка введенной пользователем информации
            // о телефоне для сохранения в БД.

            string trimmedPhone = phoneMaskedTextBox.Text.Replace("+", "");
            trimmedPhone = trimmedPhone.Replace(" ", "");

            // Если в маске есть скобки или дефисы, их тоже стоит убрать:
            trimmedPhone = trimmedPhone.Replace("(", "").Replace(")", "").Replace("-", "");

            return trimmedPhone;
        }
        private void splitContainer_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void newPartnerAttentionBackground_Click(object sender, EventArgs e)
        {
            CreateUpdatePartnerForm createUpdatePartnerForm = new CreateUpdatePartnerForm();
            DialogResult partnerSaved = createUpdatePartnerForm.ShowDialog();
        }

        private void CreateUpdatePartnerForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "master_pol_mikhailova_nadezhdaDataSet.PartnerType". При необходимости она может быть перемещена или удалена.
            this.partnerTypeTableAdapter.Fill(this.master_pol_mikhailova_nadezhdaDataSet.PartnerType);

            if (_partner != null && !_partner.isNew())
            {
                partnerBindingSource.DataSource = _partner;
            }
            UserExperienceManager.CustomizeControls(splitContainer.Panel1.Controls);
            UserExperienceManager.CustomizeControls(splitContainer.Panel2.Controls);
        }
        private void FillModelFields()
        {
            _partner.PartnerName = partnerNameTextBox.Text.Trim();
            _partner.PartnerTypeId = (int)this.partnerTypeIdComboBox.SelectedValue;
            _partner.Rating = int.Parse(this.ratingTextBox.Text);
            _partner.Address = this.addressTextBox.Text.Trim();
            _partner.Ceo = this.ceoTextBox.Text.Trim();
            _partner.Phone = Int64.Parse(GetSanitizedPhone());

            _partner.Email = this.emailTextBox.Text.Trim();
        }
        /// <summary>
        /// PKGH
        /// Проверка введенной пользователем информации.
        /// </summary>
        private void ValidateGeneral(string userInputText, string field, string messageAboutAllowedSymbols = "поле не должно быть пустым.", string pattern = @"^.+$")
        {
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            bool isValid = regex.IsMatch(userInputText.Trim());
            if (!isValid)
            {
                throw new ValidationException($"{field}: {messageAboutAllowedSymbols}");
            }
        }
        private void ValidatePartnerName()
        {
            ValidateGeneral(partnerNameTextBox.Text, "Наименование");
        }

        private void ValidateRating()
        {
            ValidateGeneral(ratingTextBox.Text, "Рейтинг", "допустимо только целое неотрицательное число.", @"^\d+$");
        }
        private void ValidateAddress()
        {
            ValidateGeneral(addressTextBox.Text, "Адрес");
        }
        private void ValidateCeo()
        {
            ValidateGeneral(ceoTextBox.Text, "Директор");
        }
        private void ValidatePhone()
        {
            ValidateGeneral(GetSanitizedPhone(), "Телефон", "должно быть 11 цифр.", @"^\d{11}$");
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Normalize the domain
                email = Regex.Replace(email, @"(@)(.+)$", DomainMapper,
                                      RegexOptions.None, TimeSpan.FromMilliseconds(200));

                // Examines the domain part of the email and normalizes it.
                string DomainMapper(Match match)
                {
                    // Use IdnMapping class to convert Unicode domain names.
                    var idn = new IdnMapping();

                    // Pull out and process domain name (throws ArgumentException on invalid)
                    string domainName = idn.GetAscii(match.Groups[2].Value);

                    return match.Groups[1].Value + domainName;
                }
            }
            catch (RegexMatchTimeoutException e)
            {
                return false;
            }
            catch (ArgumentException e)
            {
                return false;
            }

            try
            {
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private void ValidateEmail()
        {
            if (!IsValidEmail(emailTextBox.Text.Trim()))
            {
                throw new ValidationException("Неверный формат электронной почты");
            }
        }
        private void Validate()
        {
            ValidatePartnerName();
            ValidateRating();
            ValidateAddress();
            ValidateCeo();
            ValidatePhone();
            ValidateEmail();

        }

        private void ratingHintAttentionFont_Click(object sender, EventArgs e)
        {

        }

        private void saveAttentionBackground_Click(object sender, EventArgs e)
        {
            try
            {
                Validate();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Если мы зашли через пустой конструктор (создание нового), _partner будет null.
            // Нам нужно его создать перед заполнением полей.
            if (_partner == null)
            {
                _partner = new Partner();
            }

            FillModelFields();

            // ПУНКТ 2 ОТ ПРЕПОДАВАТЕЛЯ:
            // Перед сохранением, если партнер новый, добавляем его в контекст.
            if (_partner.isNew())
            {
                Program.context.Partner.Add(_partner);
            }

            DialogResult toBeSaved = MessageBox.Show("Сохранить?", "Запрос подтверждения",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (toBeSaved == DialogResult.No) return;

            try
            {
                Program.context.SaveChanges();
                MessageBox.Show("Данные сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
