using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace курсач_попытка_1
{
    public class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idClient { get; set; }

        private double points;

        public double Points
        {
            get { return points; }
            set { points = value; }
        }


        private string clientName, books;
        private double sumSpentOnBooksWithoutDisc, personalDiscount;
        
        

        public string ClientName
        {
            get { return clientName; }
            set { clientName = value; }
        }

        
        public string Books
        {
            get { return books; }
            set { books = value; }
        }
        public double SumSpentOnBooksWithoutDisc
        {
            get { return sumSpentOnBooksWithoutDisc; }
            set { sumSpentOnBooksWithoutDisc = value; }
        }
        public double PersonalDiscount
        {
            get { return personalDiscount; }
            set { personalDiscount = value; }
        }

        public Client() { }

        public Client(string clientName, string Books, double sumSpentOnBooksWithoutDisc, double personalDiscount)
        {
            this.clientName = clientName;
            this.books = Books;
            this.sumSpentOnBooksWithoutDisc = sumSpentOnBooksWithoutDisc;
            this.personalDiscount = personalDiscount;
        }

        public Client(string clientName)
        {
            this.clientName = clientName;
        }
    }

    
}
