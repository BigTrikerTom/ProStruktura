Imports System.Drawing

Imports DevComponents
Imports DevComponents.AdvTree
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls
Imports DevComponents.DotNetBar.SuperGrid

Imports Microsoft.Win32

Imports PdfSharp.Drawing
Imports PdfSharp.Pdf

Imports ProStruktura

Public Class clsStructures
#Region "Enums"
    Friend Enum WriteSettingTo
        all = 0
        Server = 1
        MailServer = 2
        Client = 3
        Other = 4
    End Enum
    Public Enum CheckBoxUctlSearchOrder
        FreeEntry
        Last30Days
        Last30Orders
    End Enum
    Friend Enum ToDates
        DateOnly
        TimeOnly
        DateTime
    End Enum
    Friend Enum PWDAction
        CreateNew
        Verify
    End Enum
    Friend Enum VarType
        Type_Boolean
        Type_String
        Type_Integer
        Type_Double
        Type_Single
        Type_Long
        Type_Date
        Type_DateAsString
    End Enum
    Friend Enum ErrorLogLevel
        el_Debug
        el_Info
        el_Warn
        el_Error
        el_Fatal
    End Enum
    Friend Enum RegHiveVal
        ClassesRoot = RegistryHive.ClassesRoot
        CurrentConfig = RegistryHive.CurrentConfig
        CurrentUser = RegistryHive.CurrentUser
        DynData = RegistryHive.DynData
        LocalMachine = RegistryHive.LocalMachine
        PerformanceData = RegistryHive.PerformanceData
        Users = RegistryHive.Users

    End Enum
#End Region
#Region "Structures"
        Friend Structure AddMaterialRowDef
        Friend BackColor1 As Color
        Friend BackColor2 As Color
        Friend DldExportedSymbol As Char
        Friend DldExportedSymbolColor As Color
        Friend ImgEdit As Image
        Friend ImgCopy As Image
        Friend ImgTrash As Image
        Friend sku_extern As String
        Friend DateFrom As Date
        Friend DateTo As Date
        Friend KW As String
        Friend employee As String
        Friend faktor01 As Double
        Friend sel_material As String
        Friend beschreibung1 As String
        Friend MaterialGroup As String
        Friend preis As Double
        Friend einheit As String
        Friend group_id As Integer
        Friend sel_menge As Double
        Friend OrderMaterial As clsLoadLists.OrderDataMaterial

    End Structure
    Friend Structure ProgramSettings
        Friend ID As Integer
        Friend TimeStamp As Date
        Friend Programm As String
        Friend Key As String
        Friend Value As Object
    End Structure
    Friend Structure SignatureFieldPosition
        Friend x As Double
        Friend y As Double
        Friend w As Double
        Friend h As Double
    End Structure
    Friend Structure CertificateInfo
        Friend PublicKeyFormat As string
        Friend Subject As String
        Friend Issuer As String
        Friend Version As Integer
        Friend ValidDate As Date
        Friend ExpiryDate As Date
        Friend Thumbprint As String
        Friend SerialNumber As String
        Friend FriendlyName As String
        Friend FriendKeyFormat As String
        Friend RawDataLength As Integer
        Friend CertificateToString As String
        Friend CertificateToXMLString As String
        Friend CertIsValid As Boolean
        Friend OwnerCountry As String
        Friend OwnerEmail As String
        Friend OwnerOrgUnit As String
        Friend OwnerOrg As String
        Friend OwnerName As String
    End Structure
    Friend Structure PdfPaths
        Friend TempPath As String
        Friend TempFile As String
        Friend TempFile1 As String
        Friend TempSignedPath As String
        Friend TempSignedFile As String
        Friend PdfPath As String
        Friend PdfFile As String

    End Structure
    Friend Structure ReportingOrderList
        Friend best_nr As String
        Friend order_date As Date
        Friend order_id As Integer
        Friend cost_centre As String
        Friend countHours As Integer
        Friend countMaterial As Integer
    End Structure
    Friend Structure FilledMailBodys
        Friend MailSubject As String
        Friend MailBodyText As String
        Friend MailBodyHtml As String
    End Structure
    Friend Structure MailRecipient
        Friend SMTP_RecipientAddress As String
        Friend SMTP_RecipientName As String
    End Structure
    Friend Structure PdfReportingHeaderDef
        Friend gfx As XGraphics
        Friend Report_posx As PdfPageReportingX
        Friend pageBorder As frmSalesConfirmation.PdfPageBorders
        Friend page As PdfPage
    End Structure


    Friend Structure WindowLocation
        Friend fLocation As Point
        Friend fWidth As Integer
        Friend fHeight As Integer
    End Structure
    Friend Structure PdfDirectedHoursReturn
        Friend WeekTotalHours As Double
        Friend posy As Double
    End Structure
    Friend Structure PdfPageDirectedHoursList
        Friend DaylyHour As List(Of PdfDaylyHours)
        Friend DaysTotalHours As Double
        Friend hourly_addition As Double
        Friend percent_addition As Double
        Friend comment As String
        Friend employee_name As String
        Friend qualification As String
    End Structure
    Friend Structure PdfDaylyHours
        Friend v_from As String
        Friend v_to As String
        Friend n_from As String
        Friend n_to As String
        Friend hour As Double
    End Structure

    Friend Structure PdfPageMaterialList
        Friend sku_extern As String
        Friend DateFrom As String
        Friend DateTo As String
        Friend TimeFrom As String
        Friend TimeTo As String
        Friend sel_menge As Double
        Friend sel_material As String
        Friend beschreibung1 As String
        Friend employee_id As Integer
        Friend employee As String
        Friend work_description As String
    End Structure
    Friend Structure PdfPageDirectedHoursX
        Friend pohx00 As Double
        Friend pohx01 As Double
        Friend pohx02 As Double
        Friend pohx03 As Double
        Friend pohx04 As Double
        Friend pohx05 As Double
        Friend pohx06 As Double
        Friend pohx07 As Double
        Friend pohx08 As Double
    End Structure
    Friend Structure PdfPageReportingX
        Friend poRx00 As Double
        Friend poRx01 As Double
        Friend poRx02 As Double
        Friend poRx03 As Double
        Friend poRx04 As Double
        Friend poRx05 As Double
        Friend poRx06 As Double
        Friend poRx07 As Double
        Friend poRx08 As Double
        Friend poRx09 As Double
    End Structure
    Friend Structure PdfPageFooterX
        Friend pomx00 As Double
        Friend pomx01 As Double
        Friend pomx02 As Double
        Friend pomx03 As Double
        Friend pomx04 As Double
        Friend pomx05 As Double
        Friend pomx06 As Double
        Friend pomx07 As Double
        Friend pomx08 As Double
        Friend pomx09 As Double
    End Structure
    Friend Structure PdfXPosWeek
        Friend day_id As Integer
        Friend weekday As String
        Friend pos_0 As Double
        Friend pos_1 As Double
        Friend pos_2 As Double
        Friend pos_3 As Double
    End Structure
    Friend Structure QueryParamPair
        Friend identifier As String
        Friend Value As Object
    End Structure
    Friend Structure SaveGridRow
        Friend rowid As String
        Friend query As String
        Friend paramList As clsLoadLists.OrderDataMaterial
    End Structure
    Friend Structure SaveGridRowHours
        Friend rowid As String
        Friend query As String
        Friend paramList As clsLoadLists.OrderDataRegie
    End Structure
    Friend Structure ReadSettingReturn
        Friend Value As String
        Friend Value_1 As String
    End Structure
    Friend Structure TypeFeiertag
        Friend NameA As String
        Friend DatumA As Date
        Friend arbeitsfrei As Boolean
    End Structure
    Friend Structure DBTestResult
        Friend Result As Boolean
        Friend Message As String
        Friend Symbol As Char
        Friend SymbolColor As Color
    End Structure
    Friend Structure ModuleDef
        Friend ModulName As String
        Friend Component As String
        Friend LicKey As String
        Friend ValidTo As Date
        Friend LicQuantity As Integer
        Friend Control1 As Object
        Friend Control2 As Object
        Friend Control3 As Object
    End Structure
    Structure ReturnStruct
        Friend Success As Boolean
        Friend StrValue As String
        Friend SaltValue As String
    End Structure
    Friend Structure TransferEditRegieDef
        Friend Employee As String
        Friend EmployeeShort As String
        Friend Comment As String
        Friend KW As String
        Friend AdditionHour As String
        Friend AdditionPercent As String
        Friend MoFrom1 As String
        Friend MoTo1 As String
        Friend MoFrom2 As String
        Friend MoTo2 As String
        Friend DiFrom1 As String
        Friend DiTo1 As String
        Friend DiFrom2 As String
        Friend DiTo2 As String
        Friend MiFrom1 As String
        Friend MiTo1 As String
        Friend MiFrom2 As String
        Friend MiTo2 As String
        Friend DoFrom1 As String
        Friend DoTo1 As String
        Friend DoFrom2 As String
        Friend DoTo2 As String
        Friend FrFrom1 As String
        Friend FrTo1 As String
        Friend FrFrom2 As String
        Friend FrTo2 As String
        Friend SaFrom1 As String
        Friend SaTo1 As String
        Friend SaFrom2 As String
        Friend SaTo2 As String
        Friend SoFrom1 As String
        Friend SoTo1 As String
        Friend SoFrom2 As String
        Friend SoTo2 As String

    End Structure
    Friend Structure TimeAddReturn
        Friend Hours As String
        Friend Minutes As Integer
    End Structure
    Friend Structure SMTPCredentials
        Friend SMTP_Password As String
        Friend SMTP_User As String
        Friend SMTP_Server As String
        Friend SMTP_NoSSL As Boolean
        Friend SMTP_SSL As Boolean
        Friend SMTP_STARTTLS As Boolean
        Friend SMTP_SenderAddress As String
        Friend SMTP_SenderName As String
        Friend SMTP_RecipientAddress As String
        Friend SMTP_RecipientName As String
        Friend SMTP_CC As String
        Friend SMTP_BCC As String
        Friend SMTP_NoSSL_Port As Integer
        Friend SMTP_SSL_Port As Integer
        Friend SMTP_STARTTLS_Port As Integer
    End Structure
    Friend Structure RegFindResult
        Friend Hive As RegistryHive
        Friend RegPath As String
        Friend Key As String
        Friend Name As String
        Friend VarType As VarType
        Friend Value As Object
    End Structure
    Friend Structure PictSize
        Friend Bild As Image
        Friend Height As Single
        Friend MaxHeight As Single
        Friend MaxWidth As Single
        Friend Width As Single
    End Structure
#End Region
End Class
