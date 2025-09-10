using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cliente
{
    internal class Fecha
    {
        private int dia;
        private int mes;
        private int annio;

        public Fecha(int pDia, int pMes, int pAnnio)
        {
            this.dia = pDia;
            this.mes = pMes;
            this.annio = pAnnio;
        }

        public Fecha()
        {
            DateTime dateTime = DateTime.Now;
            this.dia = dateTime.Day;
            this.mes = dateTime.Month;
            this.annio = dateTime.Year;
        }

        //Metodos get
        public int getDia()
        {
            return this.dia;
        }

        public int getMes()
        {
            return this.mes;
        }

        public int getAño()
        {
            return this.annio;
        }

        //Metodos Set
        public void setDia(int pDia)
        {
            this.dia = pDia;
        }

        public void setMes(int pMes)
        {
            this.mes = pMes;
        }

        public void setAño(int pAnnio)
        {
            this.annio = pAnnio;
        }

        //Metodos funcioales
        public int DiferenciaFechaMeses(Fecha fecha)
        {
            return 0;
        }

        public string ToSring()
        {
            return this.dia + "/" + this.mes + "/" + this.annio;
        }
    }
}
