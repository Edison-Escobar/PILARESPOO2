using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PILARESPOO2.Abstraccion
{
    public interface IValidador
    {
        bool EsValido(string dato);
    }

    public class ValidadorEmail : IValidador
    {
        public bool EsValido(string dato)
        {
            bool tieneArroba = false;
            bool tienePunto = false;

            foreach (char c in dato)
            {
                if (c == '@') tieneArroba = true;
                if (c == '.') tienePunto = true;
            }

            return tieneArroba && tienePunto;
        }
    }

    public class ValidadorTelefono : IValidador
    {
        public bool EsValido(string dato)
        {
            if (dato.Length != 8) return false;

            foreach (char c in dato)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
    }

    public class ValidadorDPI : IValidador
    {
        public bool EsValido(string dato)
        {
            if (dato.Length != 13) return false;

            foreach (char c in dato)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
    }

}
