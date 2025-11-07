using MongoDB.Bson;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STIvotingSystem
{
    public partial class adminLogin : Form
    {
        private MongoClient client;
        private IMongoDatabase database;
        private IMongoCollection<BsonDocument> collection;
        public adminLogin()
        {
            InitializeComponent();

            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);
            database = client.GetDatabase("admin");
            collection = database.GetCollection<BsonDocument>("adminUset");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string pw = passwordtxt.Text;
            string us = userTxt.Text;
            AdminMenu adminmenu = new AdminMenu("");



            var filter = Builders<BsonDocument>.Filter.And(
                 Builders<BsonDocument>.Filter.Eq("User", us),
                 Builders<BsonDocument>.Filter.Eq(us, pw)
            );

            var foundUser = collection.Find(filter).FirstOrDefaultAsync();

            if(foundUser != null)
            {
                adminmenu.Show();
                this.Close();
            }



        }
    }
}
