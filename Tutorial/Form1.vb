Public Class Form1


    Private Sub btnStart_Click(sender As Object, e As EventArgs)

        MsgBox("Hello World")
        MsgBox("How are you?")
        MsgBox("I hope you are well")

    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs)

        Dim stFirstName As String
        Dim stLastName As String

        stFirstName = "Godwin"
        stLastName = "Kalemera"

        MsgBox("Hello and Welcome " & stFirstName & " " & stLastName & " i hope you are doing well")

        stFirstName = "Anthony"
        stLastName = "Stiglitz"

        MsgBox("Hello and Welcome " & stFirstName & " " & stLastName & " i hope you are doing well")


    End Sub

    Private Sub btndatatypes_Click(sender As Object, e As EventArgs)
        Dim stMake As String
        Dim stModel As String
        Dim iDoors As Integer
        Dim stColor As String
        Dim bTaxed As Boolean
        Dim iEnginesize As Integer
        Dim decPrice As Decimal
        Dim dtRegistrationDate As Date

        stModel = "Escort"
        stMake = "Ford"
        iDoors = 4
        stColor = "Blue"
        bTaxed = True
        iEnginesize = 1200
        decPrice = 999.99
        dtRegistrationDate = #11/2/2026#


        MsgBox("The car is an " & stMake & " " & stModel & " with " & iDoors & " doors." &
               vbNewLine & "Registation status: " & bTaxed & " Engine type " & iEnginesize &
               "CC" & vbNewLine & "worth: $" & decPrice & vbNewLine & "Registration Date: " &
               dtRegistrationDate)



    End Sub

    Private Sub btngo_Click(sender As Object, e As EventArgs) Handles btngo.Click

    End Sub
End Class
