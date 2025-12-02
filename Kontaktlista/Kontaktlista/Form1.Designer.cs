namespace Kontaktlista
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            label1 = new Label();
            ButtonEdit = new Button();
            FirstNameBox = new TextBox();
            LastNameBox = new TextBox();
            PhoneNumberBox = new TextBox();
            ListNumberBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ButtonAdd = new Button();
            ButtonConfirm = new Button();
            ButtonDelete = new Button();
            ListClearButton = new Button();
            StatusLabel = new Label();
            buttonFavorite = new Button();
            EmailBox = new TextBox();
            label6 = new Label();
            SearchBox = new TextBox();
            label7 = new Label();
            numbersortB = new Button();
            namesortB = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(299, 46);
            listBox1.Margin = new Padding(2);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(315, 124);
            listBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(299, 24);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 1;
            label1.Text = "Contact List";
            label1.Click += label1_Click;
            // 
            // ButtonEdit
            // 
            ButtonEdit.Location = new Point(96, 46);
            ButtonEdit.Margin = new Padding(2);
            ButtonEdit.Name = "ButtonEdit";
            ButtonEdit.Size = new Size(90, 27);
            ButtonEdit.TabIndex = 3;
            ButtonEdit.Text = "Edit";
            ButtonEdit.UseVisualStyleBackColor = true;
            ButtonEdit.Click += ButtonEdit_Click;
            // 
            // FirstNameBox
            // 
            FirstNameBox.Location = new Point(122, 122);
            FirstNameBox.Margin = new Padding(2);
            FirstNameBox.Name = "FirstNameBox";
            FirstNameBox.Size = new Size(121, 27);
            FirstNameBox.TabIndex = 4;
            // 
            // LastNameBox
            // 
            LastNameBox.Location = new Point(122, 154);
            LastNameBox.Margin = new Padding(2);
            LastNameBox.Name = "LastNameBox";
            LastNameBox.Size = new Size(121, 27);
            LastNameBox.TabIndex = 5;
            // 
            // PhoneNumberBox
            // 
            PhoneNumberBox.Location = new Point(122, 186);
            PhoneNumberBox.Margin = new Padding(2);
            PhoneNumberBox.Name = "PhoneNumberBox";
            PhoneNumberBox.Size = new Size(121, 27);
            PhoneNumberBox.TabIndex = 6;
            // 
            // ListNumberBox
            // 
            ListNumberBox.Location = new Point(122, 80);
            ListNumberBox.Margin = new Padding(2);
            ListNumberBox.Name = "ListNumberBox";
            ListNumberBox.Size = new Size(121, 27);
            ListNumberBox.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 122);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 8;
            label2.Text = "First name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 154);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 9;
            label3.Text = "Last name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 186);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(105, 20);
            label4.TabIndex = 10;
            label4.Text = "Phone number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 80);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 11;
            label5.Text = "List number";
            // 
            // ButtonAdd
            // 
            ButtonAdd.Location = new Point(10, 46);
            ButtonAdd.Margin = new Padding(2);
            ButtonAdd.Name = "ButtonAdd";
            ButtonAdd.Size = new Size(74, 27);
            ButtonAdd.TabIndex = 12;
            ButtonAdd.Text = "Add";
            ButtonAdd.UseVisualStyleBackColor = true;
            ButtonAdd.Click += ButtonAdd_Click;
            // 
            // ButtonConfirm
            // 
            ButtonConfirm.Location = new Point(12, 320);
            ButtonConfirm.Margin = new Padding(2);
            ButtonConfirm.Name = "ButtonConfirm";
            ButtonConfirm.Size = new Size(90, 27);
            ButtonConfirm.TabIndex = 13;
            ButtonConfirm.Text = "Confirm";
            ButtonConfirm.UseVisualStyleBackColor = true;
            ButtonConfirm.Click += ButtonConfirm_Click;
            // 
            // ButtonDelete
            // 
            ButtonDelete.Location = new Point(190, 46);
            ButtonDelete.Margin = new Padding(2);
            ButtonDelete.Name = "ButtonDelete";
            ButtonDelete.Size = new Size(90, 27);
            ButtonDelete.TabIndex = 14;
            ButtonDelete.Text = "Delete";
            ButtonDelete.UseVisualStyleBackColor = true;
            ButtonDelete.Click += ButtonDelete_Click_1;
            // 
            // ListClearButton
            // 
            ListClearButton.Location = new Point(524, 183);
            ListClearButton.Margin = new Padding(2);
            ListClearButton.Name = "ListClearButton";
            ListClearButton.Size = new Size(90, 27);
            ListClearButton.TabIndex = 15;
            ListClearButton.Text = "Clear List";
            ListClearButton.UseVisualStyleBackColor = true;
            ListClearButton.Click += ListClearButton_Click;
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Location = new Point(11, 298);
            StatusLabel.Margin = new Padding(2, 0, 2, 0);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(49, 20);
            StatusLabel.TabIndex = 16;
            StatusLabel.Text = "Status";
            // 
            // buttonFavorite
            // 
            buttonFavorite.Location = new Point(299, 181);
            buttonFavorite.Name = "buttonFavorite";
            buttonFavorite.Size = new Size(75, 31);
            buttonFavorite.TabIndex = 0;
            buttonFavorite.Text = "Favorit";
            buttonFavorite.Click += buttonFavorite_Click_1;
            // 
            // EmailBox
            // 
            EmailBox.Location = new Point(122, 227);
            EmailBox.Name = "EmailBox";
            EmailBox.Size = new Size(125, 27);
            EmailBox.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(29, 227);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 18;
            label6.Text = "Email";
            // 
            // SearchBox
            // 
            SearchBox.Location = new Point(388, 227);
            SearchBox.Name = "SearchBox";
            SearchBox.Size = new Size(125, 27);
            SearchBox.TabIndex = 19;
            SearchBox.TextChanged += SearchBox_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(409, 254);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 20;
            label7.Text = "Search Bar";
            // 
            // numbersortB
            // 
            numbersortB.Location = new Point(511, 12);
            numbersortB.Name = "numbersortB";
            numbersortB.Size = new Size(126, 29);
            numbersortB.TabIndex = 21;
            numbersortB.Text = "sort by number";
            numbersortB.UseVisualStyleBackColor = true;
            numbersortB.Click += numbersortB_Click;
            // 
            // namesortB
            // 
            namesortB.Location = new Point(390, 12);
            namesortB.Name = "namesortB";
            namesortB.Size = new Size(115, 29);
            namesortB.TabIndex = 22;
            namesortB.Text = "sort by name";
            namesortB.UseVisualStyleBackColor = true;
            namesortB.Click += namesortB_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 360);
            Controls.Add(namesortB);
            Controls.Add(numbersortB);
            Controls.Add(label7);
            Controls.Add(SearchBox);
            Controls.Add(label6);
            Controls.Add(EmailBox);
            Controls.Add(buttonFavorite);
            Controls.Add(StatusLabel);
            Controls.Add(ListClearButton);
            Controls.Add(ButtonDelete);
            Controls.Add(ButtonConfirm);
            Controls.Add(ButtonAdd);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(ListNumberBox);
            Controls.Add(PhoneNumberBox);
            Controls.Add(LastNameBox);
            Controls.Add(FirstNameBox);
            Controls.Add(ButtonEdit);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Label label1;
        private Button Add_Button;
        private Button ButtonEdit;
        private TextBox FirstNameBox;
        private TextBox LastNameBox;
        private TextBox PhoneNumberBox;
        private TextBox ListNumberBox;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button ButtonAdd;
        private Button ButtonConfirm;
        private Button ButtonDelete;
        private Button ListClearButton;
        private Label StatusLabel;
        private Button buttonFavorite;
        private TextBox EmailBox;
        private Label label6;
        private TextBox SearchBox;
        private Label label7;
        private Button numbersortB;
        private Button namesortB;
    }
}
