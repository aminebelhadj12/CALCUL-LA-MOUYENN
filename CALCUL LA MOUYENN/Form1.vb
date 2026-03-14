Public Class Form1
    ' Liste pour stocker les noms
    Dim noms() As String = {}
    ' Tableau pour stocker les notes
    Dim notes() As Double = {}
    ' Compteur de stagiaires ajoutés
    Dim nbStagiaires As Integer = 0
    Private Sub Label3_Click(sender As Object, e As EventArgs)


    End Sub

    Private Sub txtNom_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        ' 1. Lire les saisies
        Dim nom As String = txtNom.Text.Trim()
        Dim note As Double
        ' 2. Valider que les champs ne sont pas vides
        If nom = "" Then
            MsgBox("Veuillez entrer un nom.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        ' 3. Convertir la note en nombre (valider la saisie)
        If Not Double.TryParse(txtNote.Text, note) Then
            MsgBox("La note doit être un nombre.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        ' 4. Vérifier que la note est entre 0 et 20
        If note < 0 Or note > 20 Then
            MsgBox("La note doit être entre 0 et 20.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        ' 5. Agrandir les tableaux et ajouter les données
        nbStagiaires += 1
        ReDim Preserve noms(nbStagiaires - 1)
        ReDim Preserve notes(nbStagiaires - 1)
        noms(nbStagiaires - 1) = nom
        notes(nbStagiaires - 1) = note
        ' 6. Afficher dans la ListBox
        lstNotes.Items.Add(nom & " --> " & note & "/20")
        ' 7. Vider les champs pour la prochaine saisie
        txtNom.Clear()
        txtNote.Clear()
        txtNom.Focus()
    End Sub

    Private Sub txtNom_TextChanged(sender As Object, e As EventArgs) Handles txtNom.TextChanged

    End Sub

    Private Sub btnCalculer_Click(sender As Object, e As EventArgs) Handles btnCalculer.Click
        ' Verifier qu'il y a au moins un stagiaire
        If nbStagiaires = 0 Then
            MsgBox("Aucun stagiaire ajouté !")
            Exit Sub
        End If
        ' --- Calculs ---
        Dim somme As Double = 0
        Dim maximum As Double = notes(0) ' on part du 1er élément
        Dim admis As Integer = 0
        For i As Integer = 0 To nbStagiaires - 1
            somme += notes(i)
            If notes(i) > maximum Then maximum = notes(i)
            If notes(i) >= 10 Then admis += 1
        Next
        Dim moyenne As Double = somme / nbStagiaires
        ' --- Affichage ---
        lblResultat.Text = "Moyenne : " & Math.Round(moyenne, 2) & "/20" & vbNewLine &
"Note max : " & maximum & "/20" & vbNewLine &
"Admis : " & admis & " / " & nbStagiaires
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        noms = {}
        notes = {}
        nbStagiaires = 0
        lstNotes.Items.Clear()
        lblResultat.Text = ""
        txtNom.Clear()
        txtNote.Clear()
    End Sub

End Class
