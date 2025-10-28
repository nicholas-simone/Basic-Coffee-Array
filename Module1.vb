Module Module1

    Sub Main()
        ' Declare variables
        Dim AddIn As String            ' Add-in ordered by customer
        Const NUM_ITEMS As Integer = 5 ' Named constant

        ' Initialized array of add-ins
        Dim AddIns() As String = {"Cream", "Cinnamon", "Chocolate", "Amaretto", "Whiskey"}

        ' Initialized array of add-in prices
        Dim AddInPrices() As Double = {0.89, 0.25, 0.59, 1.5, 1.75}
        ' Declare a Flag variable, which is Boolean

        Dim X As Integer                ' Loop control variable
        Dim OrderTotal As Double = 2.0 ' All orders start with a 2.00 charge
        Dim FoundIt As Boolean


        ' Get user input
        AddIn = InputBox$("Enter coffee add-in or XXX to quit: ")

        ' complete this line of code
        Do While AddIn <> "XXX"
            FoundIt = False
            ' Loop through array
            For X = 0 To NUM_ITEMS - 1 'Explain what is going on here ** This effectively states, if the loop control variable is 0 to 1 less than the amount of NUM_ITEMS, which is the constant integer of 5, to continue with this part of the loop.

                ' Test for a match
                If AddIn = AddIns(X) Then
                    FoundIt = True      ' Set flag
                    System.Console.WriteLine(AddIn & " Price is $" & AddInPrices(X))
                    ' Keep track of order total
                    ' Complete this line of code
                    OrderTotal = OrderTotal + AddInPrices(X)
                End If
                ' what goes here?
            Next X
            ' Test to see if item was found
            If FoundIt = False Then
                System.Console.WriteLine("Sorry we do not carry that.")
            End If
            'something needs to go here
            AddIn = InputBox$("Enter coffee add-in or XXX to quit: ")
        Loop
        System.Console.WriteLine("Order Total is $" & OrderTotal)

        'What if I want to see how many items are in the addIns array?
        Console.WriteLine("Searched the AddIn array, which amounts to: " & AddIns.Length & " items!")
        Console.WriteLine("Press any key to continue. . .")
        Console.ReadKey()
    End Sub


End Module
