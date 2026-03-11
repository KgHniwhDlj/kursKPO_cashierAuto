using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач_попытка_1
{

    using System.ComponentModel.DataAnnotations;

   /* public class Sale
    {
        [Key]
        public int idChek { get; set; }
        public int idClient { get; set; }
        public int idSalesman { get; set; }
        public double Sum { get; set; }
        public double ResSum { get; set; }
        public string SaleDate { get; set; }
        public string Books { get; set; }
        public string InteractionType { get; set; }
    }*/

     public class Sale
     {

         [DatabaseGenerated(DatabaseGeneratedOption.Identity)]


         private int IDSalesman, IDClient, IDCheck; 
             private double sum, discount, resSum;
         private string interactionType;

        [Key]
         public int idChek
         {
             get { return IDCheck; }
             set { IDCheck = value; }
         }
         public int idSalesman
         {
             get { return IDSalesman; }
             set { IDSalesman = value; }
         }

         public int idClient
         {
             get { return IDClient; }
             set { IDClient = value; }
         }
         public double Sum
         {
             get { return sum; }
             set { sum = value; }
         }
         public double Discount
         {
             get { return discount; }
             set { discount = value; }
         }

         public double ResSum
         {
             get { return resSum; }
             set { resSum = value; }
         }

         public string SaleDate
         {
             get; set;
         }

         public string InteractionType // Свойство для типа взаимодействия
         {
             get { return interactionType; }
             set { interactionType = value; }
         }

     public string Books { get; set; } // Новое свойство для книг

     public Sale() { }

         public Sale(int idSalesman, int idClient, double Sum, string saleDate, double resSum, string books)
         {
             this.IDSalesman = idSalesman;
             this.IDClient = idClient;
             this.sum = Sum;
             this.Books = books;
             this.resSum = resSum;
             this.SaleDate = saleDate;
             this.InteractionType = interactionType;

         }
     }
}
