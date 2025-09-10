using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cliente
{
    internal class Empleado
    {
        private string nombre;
        private string apellido;
        private char genero;
        private decimal salario;
        private Fecha fechaNacimiento;
        private Fecha fechaIngreso;


        public Empleado(string pNombre, string pApellido, char pGenero)
        {
            this.nombre = pNombre;
            this.apellido = pApellido;
            this.genero = pGenero;
            this.salario = 0;
            this.fechaNacimiento = new Fecha();
            this.fechaIngreso = new Fecha();
        }

        public Empleado(string pNombre, string pApellido, char pGenero, decimal pSalario)
        {
            this.nombre = pNombre;
            this.apellido = pApellido;
            this.genero = pGenero;
            this.salario = pSalario;
            this.fechaNacimiento = new Fecha();
            this.fechaIngreso = new Fecha();
        }

        public Empleado(string pNombre, string pApellido, char pGenero, decimal pSalario, Fecha pFechaNacimiento, Fecha pFechaIngreso)
        {
            this.nombre = pNombre;
            this.apellido = pApellido;
            this.genero = pGenero;
            this.salario = pSalario;
            this.fechaNacimiento = pFechaNacimiento;
            this.fechaIngreso = pFechaIngreso;
        }


        public string getNombre()
        {
            return this.nombre;
        }

        public string getApellido()
        {
            return this.apellido;
        }

        public char getGenero()
        {
            return this.genero;
        }

        public decimal getSalario()
        {
            return this.salario;
        }

        public Fecha getFechaNacimiento()
        {
            return this.fechaNacimiento;
        }

        public Fecha getFechaIngreso()
        {
            return this.fechaIngreso;
        }

        //Metodos set

        public void setNombre(string pNombre)
        {
            this.nombre = pNombre;
        }

        public void setApellido(string pApellido)
        {
            this.apellido = pApellido;
        }

        public void setGenero(char pGenero)
        {
            this.genero = pGenero;
        }

        public void setSalario(decimal pSalario)
        {
            this.salario = pSalario;
        }

        public void setFechaNacimiento(Fecha pFechaNacimiento)
        {
            this.fechaNacimiento = pFechaNacimiento;
        }

        public void setFechaIngreso(Fecha pFechaIngreso)
        {
            this.fechaIngreso = pFechaIngreso;
        }
    }
}
