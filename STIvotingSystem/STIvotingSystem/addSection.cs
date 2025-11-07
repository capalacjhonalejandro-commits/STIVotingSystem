using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STIvotingSystem
{
    public partial class addSection: Form
    {

        private MongoClient client;
        private IMongoDatabase databaseEvent;
        private IMongoDatabase databaseSection;


        public addSection()
        {
            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);

            InitializeComponent();
        }
    }
}
