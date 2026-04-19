using MediatR;

namespace Presentacion.WindowsForms
{
    public partial class frmPrincipal : Form
    {
        private readonly IMediator _mediator;

        public frmPrincipal(IMediator mediator)
        {
            InitializeComponent();
            _mediator = mediator;
        }

        private void menu_personas()
        {
            frmPersonas personas = new frmPersonas(_mediator);
            personas.MdiParent = this;
            personas.Show();
        }

        private void personaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            menu_personas();

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            menu_personas();
        }
    }
}
