Public Class Program
    Private Sub openAgeChecker_Click(sender As Object, e As EventArgs) Handles opnAgeChecker.Click
        Dim AgeChecker As New AgeChecker()
        AgeChecker.ShowDialog()
    End Sub

    Private Sub displayName_Click(sender As Object, e As EventArgs) Handles opnDisplayName.Click
        Dim nameDisplayer As New NameDisplayer()
        nameDisplayer.ShowDialog()
    End Sub

    Private Sub SimpleToDoList_Click(sender As Object, e As EventArgs) Handles opnColorChanger.Click
        Dim colorChanger As New ColorChanger()
        colorChanger.ShowDialog()
    End Sub

    Private Sub loginForm_Click(sender As Object, e As EventArgs) Handles opnLoginForm.Click
        Dim loginForm As New LoginForm()
        loginForm.ShowDialog()
    End Sub

    Private Sub comboBoxNat_Click(sender As Object, e As EventArgs) Handles opnToDoList.Click
        Dim toDoList As New ToDoList()
        toDoList.ShowDialog()
    End Sub

    Private Sub opnTrafficLightSimulator_Click(sender As Object, e As EventArgs) Handles opnTrafficLightSimulator.Click
        Dim trafficLightSimulator As New TrafficLightSimulator()
        trafficLightSimulator.ShowDialog()
    End Sub

    Private Sub opnGradeCalculator_Click(sender As Object, e As EventArgs) Handles opnGradeCalculator.Click
        Dim gradeCalculator As New GradeCalculator()
        gradeCalculator.ShowDialog()
    End Sub

    Private Sub btnConverter_Click(sender As Object, e As EventArgs) Handles btnConverter.Click
        Dim measurementConverter As New UnitConverter()
        measurementConverter.ShowDialog()
    End Sub

    Private Sub opnEmployeeManagementSystem_Click(sender As Object, e As EventArgs) Handles opnEmployeeManagementSystem.Click
        Dim employeeManagementSystem As New EmployeeManagementSystem()
        employeeManagementSystem.ShowDialog()
    End Sub

    Private Sub opnQuizApplication_Click(sender As Object, e As EventArgs) Handles opnQuizApplication.Click
        Dim quizApplication As New QuizApplication()
        quizApplication.ShowDialog()
    End Sub

    Private Sub opnStudentEnrollmentSystem_Click(sender As Object, e As EventArgs) Handles opnStudentEnrollmentSystem.Click
        Dim studentEnrollmentSystem As New StudentEnrollmentSystem()
        studentEnrollmentSystem.ShowDialog()
    End Sub

    Private Sub opnExpenseTracker_Click(sender As Object, e As EventArgs) Handles opnExpenseTracker.Click
        Dim expenseTracker As New ExpenseTracker()
        expenseTracker.ShowDialog()
    End Sub

    Private Sub opnInformationManagementSystem_Click(sender As Object, e As EventArgs) Handles opnInformationManagementSystem.Click
        Dim informationManagementSystem As New InformationManagementSystem()
        informationManagementSystem.ShowDialog()
    End Sub

    Private Sub opnStudentEnrollmentSystem_Click_1(sender As Object, e As EventArgs) Handles opnStudentEnrollmentSystem.Click

    End Sub
End Class
