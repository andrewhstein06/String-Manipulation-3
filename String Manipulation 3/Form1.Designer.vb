<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.radcounty = New System.Windows.Forms.RadioButton()
        Me.reddontcounty = New System.Windows.Forms.RadioButton()
        Me.grbyvowel = New System.Windows.Forms.GroupBox()
        Me.lblInputmessage = New System.Windows.Forms.Label()
        Me.txtInputWord = New System.Windows.Forms.TextBox()
        Me.lblnumberofconstants = New System.Windows.Forms.Label()
        Me.lblnumberofvowels = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.grbyvowel.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(375, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'btnGO
        '
        Me.btnGO.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.btnGO.Location = New System.Drawing.Point(14, 82)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(100, 44)
        Me.btnGO.TabIndex = 1
        Me.btnGO.Text = "GO"
        Me.btnGO.UseVisualStyleBackColor = False
        '
        'radcounty
        '
        Me.radcounty.AutoSize = True
        Me.radcounty.Checked = True
        Me.radcounty.Location = New System.Drawing.Point(6, 19)
        Me.radcounty.Name = "radcounty"
        Me.radcounty.Size = New System.Drawing.Size(43, 17)
        Me.radcounty.TabIndex = 2
        Me.radcounty.TabStop = True
        Me.radcounty.Text = "Yes"
        Me.radcounty.UseVisualStyleBackColor = True
        '
        'reddontcounty
        '
        Me.reddontcounty.AutoSize = True
        Me.reddontcounty.Location = New System.Drawing.Point(6, 42)
        Me.reddontcounty.Name = "reddontcounty"
        Me.reddontcounty.Size = New System.Drawing.Size(39, 17)
        Me.reddontcounty.TabIndex = 3
        Me.reddontcounty.Text = "No"
        Me.reddontcounty.UseVisualStyleBackColor = True
        '
        'grbyvowel
        '
        Me.grbyvowel.Controls.Add(Me.radcounty)
        Me.grbyvowel.Controls.Add(Me.reddontcounty)
        Me.grbyvowel.Location = New System.Drawing.Point(140, 34)
        Me.grbyvowel.Name = "grbyvowel"
        Me.grbyvowel.Size = New System.Drawing.Size(200, 92)
        Me.grbyvowel.TabIndex = 4
        Me.grbyvowel.TabStop = False
        Me.grbyvowel.Text = "Do you want to count y as a vowel?"
        '
        'lblInputmessage
        '
        Me.lblInputmessage.AutoSize = True
        Me.lblInputmessage.Location = New System.Drawing.Point(10, 30)
        Me.lblInputmessage.Name = "lblInputmessage"
        Me.lblInputmessage.Size = New System.Drawing.Size(115, 26)
        Me.lblInputmessage.TabIndex = 5
        Me.lblInputmessage.Text = "Please enter your word" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Do not enter spaces"
        '
        'txtInputWord
        '
        Me.txtInputWord.Location = New System.Drawing.Point(12, 59)
        Me.txtInputWord.Name = "txtInputWord"
        Me.txtInputWord.Size = New System.Drawing.Size(100, 20)
        Me.txtInputWord.TabIndex = 6
        '
        'lblnumberofconstants
        '
        Me.lblnumberofconstants.AutoSize = True
        Me.lblnumberofconstants.Location = New System.Drawing.Point(11, 140)
        Me.lblnumberofconstants.Name = "lblnumberofconstants"
        Me.lblnumberofconstants.Size = New System.Drawing.Size(10, 13)
        Me.lblnumberofconstants.TabIndex = 7
        Me.lblnumberofconstants.Text = " "
        '
        'lblnumberofvowels
        '
        Me.lblnumberofvowels.AutoSize = True
        Me.lblnumberofvowels.Location = New System.Drawing.Point(12, 172)
        Me.lblnumberofvowels.Name = "lblnumberofvowels"
        Me.lblnumberofvowels.Size = New System.Drawing.Size(10, 13)
        Me.lblnumberofvowels.TabIndex = 8
        Me.lblnumberofvowels.Text = " "
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(375, 204)
        Me.Controls.Add(Me.lblnumberofvowels)
        Me.Controls.Add(Me.lblnumberofconstants)
        Me.Controls.Add(Me.txtInputWord)
        Me.Controls.Add(Me.lblInputmessage)
        Me.Controls.Add(Me.grbyvowel)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "String Manipulation #3"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.grbyvowel.ResumeLayout(False)
        Me.grbyvowel.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnGO As Button
    Friend WithEvents radcounty As RadioButton
    Friend WithEvents reddontcounty As RadioButton
    Friend WithEvents grbyvowel As GroupBox
    Friend WithEvents lblInputmessage As Label
    Friend WithEvents txtInputWord As TextBox
    Friend WithEvents lblnumberofconstants As Label
    Friend WithEvents lblnumberofvowels As Label
End Class
