using MongoDB.Bson;
using MongoDB.Driver;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace STIvotingSystem
{
    public partial class Form1 : Form
    {

        private MongoClient client;
        private IMongoDatabase database;
        private IMongoCollection<BsonDocument> collection;
        public Form1()
        {

            InitializeComponent();

            string connectionString = "mongodb://localhost:27017";
            client = new MongoClient(connectionString);
            database = client.GetDatabase("admin");
            collection = database.GetCollection<BsonDocument>("adminUset");

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string txt1 = label3.Text;

            if(txt1.Equals("Student Name:"))
            {

                if(string.IsNullOrEmpty(textBox1.Text) && string.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("Please enter both Student Name and Voter Pin");
                }
                else
                {
                    string username = textBox1.Text;
                    

                    AdminMenu votingU = new AdminMenu(username);
                    votingU.Show();
                    this.Hide();
                }
                    
            }
            else
            {
                string pw = textBox2.Text;
                string us = textBox1.Text;

                 var filter = Builders<BsonDocument>.Filter.And(
                     Builders<BsonDocument>.Filter.Eq("User", us),
                       Builders<BsonDocument>.Filter.Eq(us, pw)
                );

               var foundUser = await collection.Find(filter).FirstOrDefaultAsync();

               if(string.IsNullOrEmpty(textBox1.Text) && string.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("Please enter both username and password");
                }
                else
                {
                    if (foundUser != null)
                    {
                        string username = textBox1.Text;
                        AdminMenu adminmenu = new AdminMenu(username);
                        adminmenu.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong Input");
                    }
                }
            
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string txt1 = label3.Text;

            if (txt1.Equals("Student Name:")){
                label3.Text = "                 User:";
                label4.Text = "Password:";
                label5.Show();
            }
            else
            {
                label3.Text = "Student Name:";
                label4.Text = "Voter PIN:";
                label5.Hide();
            }


        }
    }
}
