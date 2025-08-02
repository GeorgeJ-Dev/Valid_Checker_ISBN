Imports System

Module Program
    Sub Main()

        Console.WriteLine("Enter your 13 digit ISBN")
        Console.WriteLine()

        Dim ISBN(12) As Integer
        Dim count As Integer
        Dim CalculatedDigit As Integer
        Dim waight(1) As Integer

        waight(0) = 1
        waight(1) = 3

        Dim waightcount As Integer = 0

        Dim NumbersIn As Integer = 0

        Dim InPut As String = Console.ReadLine

        For Each ch In InPut

            If IsNumeric(ch) Then

                Dim tempST As String = ch

                ISBN(NumbersIn) = CInt(tempST)

                NumbersIn += 1

            End If

            If NumbersIn = 14 Then

                Console.WriteLine("The Number is a NOT valid ISBN " & InPut)
                Exit Sub

            End If

        Next

        Do Until count = 13

            If waightcount = 1 Then

                CalculatedDigit += ISBN(count) * 3

            ElseIf waightcount = 0 Then

                CalculatedDigit += ISBN(count)

            End If

            count += 1
        Loop

        Console.WriteLine()
        Console.WriteLine(CalculatedDigit & " Mod 10")
        Console.WriteLine()


        CalculatedDigit = CalculatedDigit Mod 10

        If CalculatedDigit = 0 Then

            Console.WriteLine("The Number is a valid ISBN " & InPut)

        ElseIf 10 - CalculatedDigit = ISBN(12) Then

            Console.WriteLine("The Number is a valid ISBN " & InPut)

        Else

            Console.WriteLine("The Number is a NOT valid ISBN " & InPut)

        End If




    End Sub
End Module

'9, 7, 8, 0, 0, 9, 9, 4, 1, 0, 6, 7, 6

'9, 7, 8, 1, 8, 5, 7, 0, 2, 8, 8, 9, 4
