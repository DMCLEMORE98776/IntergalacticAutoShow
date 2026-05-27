using System.Drawing.Text;

namespace Intergalactic_Galaxy_Auto_Show
{
    public partial class MainForm : Form
    {



        public MainForm()
        {
            InitializeComponent();
        }

        // This runs the form once it starts - auto
        private void MainForm_Load(object sender, EventArgs e)
        {
            // This is where you load the values into the combo box before you make changes
            // This is to create a navigation for the pages, so that we can navigate to the different pages in the application
            CMBNavigation.Items.Add("HOME");
            CMBNavigation.Items.Add("PRIZES");
            CMBNavigation.Items.Add("ENTRY");
            CMBNavigation.SelectedIndex = 0;

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {




            // This will set the background for each page, so that we can differentiate between the pages in the application




            if (CMBNavigation.SelectedItem.ToString() == "PRIZES")
            {
                lblWelcome.Text = "Welcome to the Prizes Page! \nHere you can find all the information about the prizes that you can win in our Intergalactic Galaxy Auto Show.";
                this.BackgroundImage = Properties.Resources.PRIZES;
            }

            else if (CMBNavigation.SelectedItem.ToString() == "ENTRY")
            {
                lblWelcome.Text = "Here is the entry form! \nFill out with your information and hit submit to enter!";
                this.BackgroundImage = Properties.Resources.ENTRY;

            }
            else if (CMBNavigation.SelectedItem.ToString() == "HOME")
            {
                lblWelcome.Text = "Welcome to the Intergalactic Galaxy Auto Show! \nWe are excited to have you here and hope you enjoy exploring our collection of vehicles from across the galaxy!";
                this.BackgroundImage = Properties.Resources.HOME;


            }


        }



        private void LblWelcome_Click(object sender, EventArgs e)
        {
            // This is the lable to welcome our users to the website
            lblWelcome.Text = "Welcome to the Intergalactic Galaxy Auto Show! \nWe are excited to have you here and hope you enjoy exploring our collection of vehicles from across the galaxy. \nWhether you're a fan of sleek starships, rugged off-roaders, or anything in between, we have something for everyone.";

        }



        // This needs a method that will update the credits once submit button is clicked.
        private void WalletCredits_Click(object sender, EventArgs e)
        {

            // this is the wallet credits for the user, it allows a user to submit to participate in the auto show
            int WalletCredits = 1000;
            lblWalletCredits.Text = "You Have " + WalletCredits + " Credits Left";

        }
        // This is the submit button for the entry form, it will check if the user has enough credits to submit and then it will update the credits and show a message to the user
        private void button1_Click(object sender, EventArgs e)
        {
            if (CMBNavigation.SelectedItem.ToString() == "ENTRY")


                if (BTNSubmit.Enabled == true)
                {

                    int WalletCredits = 1000;
                    WalletCredits -= 100;
                    lblWalletCredits.Text = "You Have " + WalletCredits + " Credits Left";

                    // This is the congrats message for the user once they submit their entry, it will also update the submit button to say "Lets Go!" to encourage the user to explore the rest of the website
                    lblWelcome.Text = "Your entry has been submitted! Good luck!";
                    lblSubmit.Text = "Lets Go!";
                }

        }

        private void MTBSubmit_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {


        }
        // this is the label that encourages the user to submit their name before they hit submit.
        private void lblSubmit_Click(object sender, EventArgs e)
        {
            lblSubmit.Text = "Submit your name!";
        }
    }
}