using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copiaValue = originalValue;

            copiaValue++;

            Product copiaProduct = product;

            copiaProduct.SetDescription("Producto Modificado");

            return $"{originalValue}-{copiaValue}-{copiaProduct.GetDescription()}";
        }
    }
}
