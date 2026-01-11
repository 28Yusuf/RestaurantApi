using Application.Validations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Extensions
{
    public static class CollectionExtensionMethods
    {
        public static string ValidationErrorMessagesWithNewLine(this List<ValidationErrorModel> model)
        {
            StringBuilder sb = new();
            foreach (var error in model)
            {
                sb.Append(error.ErrorMessage);
                sb.Append(Environment.NewLine);
            }

            return sb.ToString();
        }

        public static string ValidationErrorMessagesWithSeperator(this List<ValidationErrorModel> model)
        {
            StringBuilder sb = new();
            foreach (var error in model)
            {
                sb.Append(error.ErrorMessage);
                sb.Append("*#");
            }

            return sb.ToString();
        }
    }
}
