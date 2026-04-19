using Application_Layer.Cooperativa.DTOs.Persona;
using Application_Layer.Cooperativa.Features.Persona.Queries.GetPersonaByFiltro;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MediatR;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;


namespace Presentacion.WindowsForms
{
    public partial class frmPersonas : Form
    {
        private readonly IMediator _mediator;
        public frmPersonas(IMediator mediator)
        {
            InitializeComponent();
            _mediator = mediator;
            this.Load += frmPersonas_Load;
        }

        private async void frmPersonas_Load(object sender, EventArgs e)
        {
            await CargarDatosAsync();

        }

        private async Task CargarDatosAsync()
        {
            try
            {
                var filtro = new PersonaFiltroDto
                {
                    Nombres = "",

                };

                var personas = await _mediator.Send(new GetPersonaByFiltroQuery(filtro));
                personaDto_BindingSource.DataSource = personas;
                
            }
            catch (ValidationException ex)
            {
                MessageBox.Show($"Error de validación:\n{string.Join("\n", ex.Errors.Select(e => e.ErrorMessage))}",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
