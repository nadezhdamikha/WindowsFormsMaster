using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsMaster.CustomControls;
using WindowsFormsMaster.Models;
using WindowsFormsMaster.Services;


namespace WindowsFormsMaster.AppForms
{
    public partial class MainForm : ParentForm
    {
        public MainForm()
        {
            InitializeComponent();

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "master_pol_mikhailova_nadezhdaDataSet.Partner". При необходимости она может быть перемещена или удалена.
            //this.partnerTableAdapter.Fill(this.master_pol_mikhailova_nadezhdaDataSet.Partner);
            ShowPartners();
            UserExperienceManager.CustomizeControls(splitContainer.Panel1.Controls);
        }

        private void ShowPartners()
        {
            // 1. Очищаем панель перед добавлением (на случай повторного вызова)
            flowLayoutPanel.Controls.Clear();

            // 2. Берем список партнеров из базы и сортируем их по имени
            List<Partner> partners = Program.context.Partner.OrderBy(p => p.PartnerName).ToList();

            // 3. Для каждого партнера из списка создаем плитку (UserControl)
            foreach (Partner partner in partners)
            {
                // Создаем наш контрол и передаем в него данные партнера
                UserControl1 control = new UserControl1(partner);

                // Добавляем плитку на FlowLayoutPanel
                flowLayoutPanel.Controls.Add(control);
            }
        }

        private void ClearPartnerList()
        {
            splitContainer.Panel2.Controls[0].Controls.Clear();
        }
        public void RefreshPartners()
        {
            ClearPartnerList();
            ShowPartners();
        }
        private void newPartnerAttentionBackground_Click(object sender, EventArgs e)
        {
            CreateUpdatePartnerForm createUpdatePartnerForm = new CreateUpdatePartnerForm();
            DialogResult partnerSaved = createUpdatePartnerForm.ShowDialog();
            if (partnerSaved == DialogResult.OK)
            {
                RefreshPartners();
            }
        }
        private void flowLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void partnerBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.partnerBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.master_pol_mikhailova_nadezhdaDataSet);

        }

        private void splitContainer_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void splitContainer_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
