using System.Windows.Forms;

// Formulario principal (menú inicial)
public class MainForm : Form
{
    private Button btnInventory;

    public MainForm()
    {
        Text = "Menú Principal";
        Width = 300;
        Height = 200;

        btnInventory = new Button { Text = "Ver Inventario", Dock = DockStyle.Fill };
        btnInventory.Click += (s, e) => new InventoryForm().ShowDialog();

        Controls.Add(btnInventory);
    }
}
