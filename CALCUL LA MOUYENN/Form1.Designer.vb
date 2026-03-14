<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Label1 = New Label()
        Label2 = New Label()
        txtNom = New TextBox()
        txtNote = New TextBox()
        lstNotes = New ListBox()
        btnAjouter = New Button()
        btnCalculer = New Button()
        btnReset = New Button()
        lblResultat = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(44, 20)
        Label1.TabIndex = 0
        Label1.Text = "NOM"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(251, 32)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 20)
        Label2.TabIndex = 1
        Label2.Text = "NOTE"
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(83, 29)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(162, 27)
        txtNom.TabIndex = 2
        ' 
        ' txtNote
        ' 
        txtNote.Location = New Point(310, 29)
        txtNote.Name = "txtNote"
        txtNote.Size = New Size(209, 27)
        txtNote.TabIndex = 3
        ' 
        ' lstNotes
        ' 
        lstNotes.BackColor = SystemColors.ScrollBar
        lstNotes.FormattingEnabled = True
        lstNotes.Location = New Point(589, 12)
        lstNotes.Name = "lstNotes"
        lstNotes.Size = New Size(199, 184)
        lstNotes.TabIndex = 4
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Location = New Point(39, 95)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(94, 29)
        btnAjouter.TabIndex = 5
        btnAjouter.Text = "AJOUTER"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' btnCalculer
        ' 
        btnCalculer.Location = New Point(210, 95)
        btnCalculer.Name = "btnCalculer"
        btnCalculer.Size = New Size(94, 29)
        btnCalculer.TabIndex = 6
        btnCalculer.Text = "CALCULER"
        btnCalculer.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(360, 95)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(94, 29)
        btnReset.TabIndex = 7
        btnReset.Text = "RESET"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' lblResultat
        ' 
        lblResultat.BackColor = SystemColors.Info
        lblResultat.Location = New Point(251, 192)
        lblResultat.Name = "lblResultat"
        lblResultat.Size = New Size(154, 206)
        lblResultat.TabIndex = 8
        lblResultat.Text = "Resultat"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.NavajoWhite
        ClientSize = New Size(800, 450)
        Controls.Add(lblResultat)
        Controls.Add(btnReset)
        Controls.Add(btnCalculer)
        Controls.Add(btnAjouter)
        Controls.Add(lstNotes)
        Controls.Add(txtNote)
        Controls.Add(txtNom)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        ShowIcon = False
        Text = "LA MOUYENES DES NOTES"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents txtNote As TextBox
    Friend WithEvents lstNotes As ListBox
    Friend WithEvents btnCalculer As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents lblResultat As Label
    Friend WithEvents btnAjouter As Button

End Class
