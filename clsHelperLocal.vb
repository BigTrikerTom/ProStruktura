Imports System.Drawing
Imports System.IO
Imports System.Security
Imports System.Security.AccessControl
Imports System.Security.Cryptography.X509Certificates
Imports System.Security.Principal
Imports System.Text.RegularExpressions
Imports System.Threading
Imports DevComponents.DotNetBar
Imports DevComponents.Editors
Imports System.Xml
Imports System.Security.Cryptography
Imports System.Configuration
Imports System.Security.Cryptography.Pkcs
Imports Org.BouncyCastle.Crypto
Imports Org.BouncyCastle.X509
Imports iText.Kernel.Geom
Imports DevComponents.DotNetBar.Schedule
Imports Org.BouncyCastle.Pkcs
'Imports iText.Commons.Bouncycastle.Cert
'Imports iText.Commons.Bouncycastle.X509
Imports iText.Layout.Properties
'Imports iText.Commons.Bouncycastle.Crypto
Imports iText.IO.Image
Imports iText.Kernel.Pdf
Imports iText.Signatures
Imports LiveSwitch.TextControl
Imports log4net.Core
Imports Microsoft.Win32
Imports MySql.Data.MySqlClient
Imports TimeShare_Error
Imports TimeShare_Helper
Imports PdfSharp
Imports PdfSharp.Drawing
Imports PdfSharp.Drawing.Layout
Imports PdfSharp.Pdf
Imports PdfDocument = PdfSharp.Pdf.PdfDocument
Imports PdfPage = PdfSharp.Pdf.PdfPage

Friend Class HelperLocal
    Private Shared _signatureFieldPos As clsStructures.SignatureFieldPosition

    Public Enum ReadWriteSettingFor
        all = 0
        Server = 1
        MailServer = 2
        Client = 3
        Other = 4
        Auswerter = 5
    End Enum
    Friend Structure ReadSettingReturn
        Friend Value As String
        Friend Value_1 As String
    End Structure


    Public Shared Property SignatureFieldPos() As clsStructures.SignatureFieldPosition
        Get
            Return _signatureFieldPos
        End Get
        Set(ByVal value As clsStructures.SignatureFieldPosition)
            _signatureFieldPos = value
        End Set
    End Property
    Public Shared Sub PdfSharp_DrawFilledRectangle(ByVal gfx As XGraphics,
                                                   ByVal PdfOptions As XPdfFontOptions,
                                                   ByVal X As Double,
                                                   ByVal Y As Double,
                                                   ByVal W As Double,
                                                   ByVal H As Double,
                                                   ByVal alpha As Integer,
                                                   ByVal red As Integer,
                                                   ByVal green As Integer,
                                                   ByVal blue As Integer,
                                                   ByVal drawBorder As Boolean
                                                   )
        Dim Rectangle As XRect = New XRect(X, Y, W, H)
        Dim brush As XSolidBrush = New XSolidBrush(XColor.FromArgb(alpha, red, green, blue))
        If drawBorder Then
            gfx.DrawRectangle(XPens.Black, brush, Rectangle)
        Else
            gfx.DrawRectangle(brush, Rectangle)
        End If
    End Sub
    Public Shared Sub PdfSharp_DrawString(ByVal gfx As XGraphics,
                                          ByVal PdfOptions As XPdfFontOptions, ByVal text As String, ByVal font As XFont, ByVal brush As XBrush, ByVal posx As Double, ByVal posy As Double, Optional ByVal alignment As eHorizontalAlignment = eHorizontalAlignment.Left, Optional ByVal length As Double = 0, Optional ByVal height As Double = 0, Optional ByVal Border As Boolean = False)
        If String.IsNullOrWhiteSpace(text) Then
            text = " "
        End If
        Dim size As XSize = gfx.MeasureString(text, font)
        Dim offx As Double = 0
        Dim offy As Double = 0
        If height > 0 Then
            offy = (height - size.Height) / 2
        End If
        If alignment = eHorizontalAlignment.Left OrElse (alignment = eHorizontalAlignment.Center AndAlso length = 0) Then
            If Not Border Then
                gfx.DrawString(text, font, brush, New XPoint(posx + length, posy + offy), XStringFormats.TopLeft)
            Else
            End If
        ElseIf alignment = eHorizontalAlignment.Right Then
            If Not Border Then
                gfx.DrawString(text, font, brush, New XPoint(posx - size.Width - length, posy + offy), XStringFormats.TopLeft)
            Else
            End If
        ElseIf alignment = eHorizontalAlignment.Center Then
            If Not Border Then
                offx = (length - size.Width) / 2
                gfx.DrawString(text, font, brush, New XPoint(posx + offx, posy + offy), XStringFormats.TopLeft)
            Else
            End If
        End If


    End Sub
    Public Shared Function GetTempPath() As String
        Dim ProgTempPath As String = Helper.ValPath(Application.StartupPath & "\temp", True)
        Dim WindowsTempPath As String = Helper.ValPath(System.IO.Path.GetTempPath(), True)
        WindowsTempPath = Helper.ValPath(WindowsTempPath & "ProStruktura", True)
        If MainProgram.clsMain.TempSource = "windows" Then
            Return WindowsTempPath
        Else
            Return ProgTempPath
        End If
    End Function
    Public Shared Function GetTempPath(ByVal IsProgTemp As Boolean) As String
        Dim ProgTempPath As String = Helper.ValPath(Application.StartupPath & "\temp", True)
        Dim WindowsTempPath As String = Helper.ValPath(System.IO.Path.GetTempPath(), True)
        WindowsTempPath = Helper.ValPath(WindowsTempPath & "ProStruktura", True)
        If IsProgTemp Then
            Return ProgTempPath
        Else
            Return WindowsTempPath
        End If
    End Function
    Public Shared Sub Print_Logo(ByVal gfx As XGraphics,
                                 ByVal PdfOptions As XPdfFontOptions,
                                 ByVal pen_line As XPen,
                                 ByVal Logo As Image,
                                 ByVal maxWidth As Double,
                                 ByVal maxHeight As Double,
                                 ByVal Optional pageBorder As frmSalesConfirmation.PdfPageBorders = Nothing,
                                 ByVal Optional X As Double = -1,
                                 ByVal Optional Y As Double = -1
                               )
        Dim FactorWidth As Double = 0
        Dim FactorHeight As Double = 0
        Dim CalcWidth As Double = 0
        Dim CalvHeight As Double = 0
        Try
            If Not IsNothing(Logo) Then
                Dim LogoTempFile As String = HelperLocal.GetTempPath & "CompanyLogo.jpg"
                If File.Exists(LogoTempFile) Then
                    Logo = Image.FromFile(LogoTempFile)
                End If

                ' Größenverhältnis der max. Dimension
                Dim maxRatio As Double = maxWidth / maxHeight

                ' Bildgröße und aktuelles Größenverhältnis
                Dim imgWidth As Double = Logo.Width
                Dim imgHeight As Double = Logo.Height
                Dim imgRatio As Double = imgWidth / imgHeight

                ' Bild anpassen?
                If ((imgWidth > maxWidth AndAlso maxWidth > 0) OrElse (imgHeight > maxHeight AndAlso maxHeight > 0)) Then
                    If imgRatio <= maxRatio Then
                        imgWidth = imgWidth / (imgHeight / maxHeight)
                        imgHeight = maxHeight
                    Else
                        imgHeight = imgHeight / (imgWidth / maxWidth)
                        imgWidth = maxWidth
                    End If
                End If

                If Not IsNothing(pageBorder) Then
                    If X < 0 Then
                        X = pageBorder.page_left
                    End If
                    If Y < 0 Then
                        Y = pageBorder.page_top
                    End If
                End If
                gfx.DrawImage(XImage.FromFile(LogoTempFile), X, Y, imgWidth, imgHeight)
            End If
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

    End Sub
    Public Shared Sub Print_Border(ByVal gfx As XGraphics,
                                   ByVal PdfOptions As XPdfFontOptions,
                                   ByVal pen_line As XPen,
                                   ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                   ByVal gesh As Double
                                   )
        'gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_top), New XPoint(pageBorder.page_right, pageBorder.page_top))
        'gfx.DrawLine(pen_line, New XPoint(pageBorder.page_right, pageBorder.page_top), New XPoint(pageBorder.page_right, pageBorder.page_bottom))
        'gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_bottom), New XPoint(pageBorder.page_right, pageBorder.page_bottom))
        'gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_top), New XPoint(pageBorder.page_left, pageBorder.page_bottom))

        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_top), New XPoint(pageBorder.page_right, pageBorder.page_top))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_right, pageBorder.page_top), New XPoint(pageBorder.page_right, gesh))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, gesh), New XPoint(pageBorder.page_right, gesh))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_top), New XPoint(pageBorder.page_left, gesh))
    End Sub
    Public Shared Sub Print_CoordinateGrid(ByVal gfx As XGraphics,
                                           ByVal PdfOptions As XPdfFontOptions,
                                           ByVal pen_line As XPen,
                                           ByVal page As PdfSharp.Pdf.PdfPage
                                           )
        Dim posx As Double = 0
        Dim posy As Double = 0
        Dim offx As Double = 15
        Dim offy As Double = 15
        '!? horizontal
        ' oben
        gfx.DrawLine(pen_line, New XPoint(posx, posy + offy), New XPoint(posx + page.Width.Point, posy + offy))
        ' unten
        gfx.DrawLine(pen_line, New XPoint(posx, page.Height.Point - offy), New XPoint(posx + page.Width.Point, page.Height.Point - offy))

        Dim c As Integer = 1
        For i As Double = 0 To page.Width.Point Step 10
            c += 1
            If c = 3 Then
                ' oben
                gfx.DrawLine(pen_line, New XPoint(i, posy + offy), New XPoint(i, posy + offy + 10))
                gfx.DrawString(i.ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, New XPoint(i - 5, posy + offy + 15))
                ' unten
                gfx.DrawLine(pen_line, New XPoint(i, page.Height.Point - offy - 10), New XPoint(i, page.Height.Point - offy))
                gfx.DrawString(i.ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, New XPoint(i - 5, page.Height.Point - offy - 15))
                c = 1
            Else
                ' oben
                gfx.DrawLine(pen_line, New XPoint(i, posy + offy), New XPoint(i, posy + offy + 5))
                ' unten
                gfx.DrawLine(pen_line, New XPoint(i, page.Height.Point - offy - 5), New XPoint(i, page.Height.Point - offy))
            End If
        Next
        '!? vertikal
        'links
        gfx.DrawLine(pen_line, New XPoint(posx + offx, posy), New XPoint(posx + offx, posy + page.Height.Point))
        'rechts
        gfx.DrawLine(pen_line, New XPoint(page.Width.Point - offx, posy), New XPoint(page.Width.Point - offx, posy + page.Height.Point))
        c = 1
        For i As Double = 0 To page.Height.Point Step 10
            c += 1
            If c = 3 Then
                'links
                gfx.DrawLine(pen_line, New XPoint(posx + offx, i), New XPoint(posx + offx + 10, i))
                gfx.DrawString(i.ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, New XPoint(posx + offx + 10, i + 3))
                'rechts
                gfx.DrawLine(pen_line, New XPoint(page.Width.Point - offx - 5, i), New XPoint(page.Width.Point - offx, i))
                gfx.DrawString(i.ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, New XPoint(page.Width.Point - offx - 15, i + 2))
                c = 1
            Else
                'links
                gfx.DrawLine(pen_line, New XPoint(posx + offx, i), New XPoint(posx + offx + 5, i))
                'rechts
                gfx.DrawLine(pen_line, New XPoint(page.Width.Point - offx - 5, i), New XPoint(page.Width.Point - offx, i))
            End If
        Next
    End Sub
    Public Shared Function Print_HeaderLines(ByVal gfx As XGraphics,
                                             ByVal PdfOptions As XPdfFontOptions,
                                             ByVal pen_line As XPen,
                                             ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                             ByVal PageNumber As Integer,
                                             ByVal Order As clsLoadLists.OrderData,
                                             ByVal Weekstart As Date,
                                             ByVal Weekend As Date,
                                             ByVal CalWeek As String,
                                             ByVal Logo As Image
                                             ) As Double
        Dim posy As Double = 45
        Dim posx As Double = pageBorder.page_right - 260

        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_top), New XPoint(pageBorder.page_right, pageBorder.page_top))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, pageBorder.page_top), New XPoint(pageBorder.page_left, 100))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_right, pageBorder.page_top), New XPoint(pageBorder.page_right, 100))

        '!? Logo
        Call HelperLocal.Print_Logo(gfx, PdfOptions, pen_line, Logo, 80, 65, pageBorder)

        '!? Seitenzahl
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, 65), New XPoint(pageBorder.page_left + 40, 65))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, 85), New XPoint(pageBorder.page_left + 40, 85))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left + 40, 65), New XPoint(pageBorder.page_left + 40, 85))
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Seite " & PageNumber.ToString, New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, pageBorder.page_left, 65, eHorizontalAlignment.Center, 40, 20)

        '!? Hinweisblock oben rechts
        gfx.DrawLine(pen_line, New XPoint(posx, posy), New XPoint(pageBorder.page_right, posy))
        gfx.DrawLine(pen_line, New XPoint(posx, posy), New XPoint(posx, 100))
        gfx.DrawLine(pen_line, New XPoint(posx, 100), New XPoint(pageBorder.page_right, 100))
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_right, posy), New XPoint(pageBorder.page_right, 100))

        posy = 46
        posx = pageBorder.page_right - 259
        Dim Text As String = ""
        Text = "Regiezeiten abseits des Einsatzortes sind gesondert aufzuführen und im Feld ""Bemerkung"" anzugeben"
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)
        posy = 53
        Text = "(z. Bsp. Werkstatt)"
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)
        posy = 61
        Text = "In der Spalte ""Zeit"" sind nur die abrechnungsrelevanten Arbeitszeiten ohne Pausenzeiten einzutragen."
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)
        posy = 69
        Text = "Namen der Leihfirma / des Subunternehmens im Feld ""Bemerkung"" angeben."
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)
        posy = 77
        Text = "³ Die Zuschlagsart (z.B. Feiertagsarbeit) ist im Feld ""Bemerkung"" anzugeben"
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)
        posy = 87
        Text = "¹ Qualifikation: BL = Bauleiter/Planer, M = Monteur, H = Helfer/Transportarbeiter, KF = Kranfüher/Einweiser"
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 4, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)

        '!? Überschrift, Datum & order_id
        posy = 27
        posx = 120
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "REGIE-NACHWEIS", New XFont("Verdana", 18, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Center, 240)
        posy = 30
        posx = 365
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "vom:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 370
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Weekstart.ToString("dd.MM.yyyy"), New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)
        posx = 475
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "bis:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 480
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Weekend.ToString("dd.MM.yyyy"), New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)
        posx = 690
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "NR.:", New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 695
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.order_id.ToString, New XFont("Verdana", 12, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)


        '!? Best.Nr., Pos & KW
        posy = 55
        posx = 205
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Best-Nr.:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 210
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.best_nr & "." & Order.best_nr1, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)
        posx = 365
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Pos:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 370
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.order_pos_nr, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)
        posx = 475
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "KW:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 480
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, CalWeek, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Left)

        '!? Auftraggeber & Kontaktperson
        posy = 70
        posx = 205
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftraggeber:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 210
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.customer_name, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)
        posx = 435
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Kontaktperson:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 440
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.purchaser, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)

        '!? LP-Nr & Anlage
        posy = 85
        posx = 205
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "LP-Nr.:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 210
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.construction, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)
        posx = 290
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Anlage:", New XFont("Verdana", 10, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Right)
        posx = 295
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Order.site, New XFont("Verdana", 10, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy)

        '!? Ende Kopfzeile
        posy = 100
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, posy), New XPoint(pageBorder.page_right, posy))

        Return posy
    End Function
    Public Shared Function Print_MaterialHeaderLine(ByVal gfx As XGraphics,
                                                    ByVal PdfOptions As XPdfFontOptions,
                               ByVal posy As Double,
                               ByVal Footer_posx As clsStructures.PdfPageFooterX,
                               ByVal pen_line As XPen
                               ) As Double
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx00, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx01, posy), New XPoint(Footer_posx.pomx01, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx03, posy), New XPoint(Footer_posx.pomx03, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx05, posy), New XPoint(Footer_posx.pomx05, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx06, posy), New XPoint(Footer_posx.pomx06, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx08, posy), New XPoint(Footer_posx.pomx08, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + 10))
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "von", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx01, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx03 - Footer_posx.pomx01)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "bis", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx03, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx05 - Footer_posx.pomx03)
        posy = posy + 10

        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx00, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx01, posy), New XPoint(Footer_posx.pomx01, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx02, posy), New XPoint(Footer_posx.pomx02, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx03, posy), New XPoint(Footer_posx.pomx03, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx04, posy), New XPoint(Footer_posx.pomx04, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx05, posy), New XPoint(Footer_posx.pomx05, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx06, posy), New XPoint(Footer_posx.pomx06, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx08, posy), New XPoint(Footer_posx.pomx08, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + 10))
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Pos. Nr.", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx00, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx01 - Footer_posx.pomx00)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Datum", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx01, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx02 - Footer_posx.pomx01)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Zeit", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx02, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx03 - Footer_posx.pomx02)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Datum", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx03, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx04 - Footer_posx.pomx03)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Zeit", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx04, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx05 - Footer_posx.pomx04)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Menge", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx05, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx06 - Footer_posx.pomx05)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Mitarbeiter", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx06, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx08 - Footer_posx.pomx06)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Bezeichnung", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Footer_posx.pomx08, posy + 1, eHorizontalAlignment.Center, Footer_posx.pomx09 - Footer_posx.pomx08)
        posy = posy + 10
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx09, posy))

        Return posy
    End Function
    Public Shared Function Print_MaterialLine(ByVal gfx As XGraphics,
                                              ByVal PdfOptions As XPdfFontOptions,
                               ByVal posy As Double,
                               ByVal Footer_posx As clsStructures.PdfPageFooterX,
                               ByVal pen_line As XPen,
                               ByVal PdfMaterial As clsStructures.PdfPageMaterialList
                               ) As Double

        Dim sku_extern As String = ""
        Dim DateFrom As String = ""
        Dim TimeFrom As String = ""
        Dim DateTo As String = ""
        Dim TimeTo As String = ""
        Dim sel_menge As Double = 0
        Dim beschreibung1 As String = ""
        Dim sel_material As String = ""
        Dim employee As String = ""

        If Not IsNothing(PdfMaterial.sku_extern) Then
            sku_extern = Helper_Convert.ConvertToString(PdfMaterial.sku_extern, False, "")
        End If
        If Not IsNothing(PdfMaterial.DateFrom) Then
            DateFrom = Helper_Convert.ConvertToString(PdfMaterial.DateFrom, False, "")
        End If
        If Not IsNothing(PdfMaterial.DateTo) Then
            DateTo = Helper_Convert.ConvertToString(PdfMaterial.DateTo, False, "")
        End If
        If Not IsNothing(PdfMaterial.TimeFrom) Then
            TimeFrom = Helper_Convert.ConvertToString(PdfMaterial.TimeFrom, False, "")
        End If
        If Not IsNothing(PdfMaterial.TimeTo) Then
            TimeTo = Helper_Convert.ConvertToString(PdfMaterial.TimeTo, False, "")
        End If
        If Not IsNothing(PdfMaterial.sel_menge) AndAlso PdfMaterial.sel_menge > 0 Then
            sel_menge = Helper_Convert.ConvertToDouble(PdfMaterial.sel_menge, 0)
        End If
        If Not IsNothing(PdfMaterial.beschreibung1) Then
            beschreibung1 = Helper_Convert.ConvertToString(PdfMaterial.beschreibung1, False, "")
        End If
        If Not IsNothing(PdfMaterial.sel_material) Then
            sel_material = Helper_Convert.ConvertToString(PdfMaterial.sel_material, False, "")
        End If
        If Not IsNothing(PdfMaterial.employee) Then
            employee = Helper_Convert.ConvertToString(PdfMaterial.employee, False, "")
        End If

        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx00, posy + 15))
        'gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx00, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx01, posy), New XPoint(Footer_posx.pomx01, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx02, posy), New XPoint(Footer_posx.pomx02, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx03, posy), New XPoint(Footer_posx.pomx03, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx04, posy), New XPoint(Footer_posx.pomx04, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx05, posy), New XPoint(Footer_posx.pomx05, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx06, posy), New XPoint(Footer_posx.pomx06, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx08, posy), New XPoint(Footer_posx.pomx08, posy + 15))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + 15))
        'gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + 15))

        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, sku_extern, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx00, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx01 - Footer_posx.pomx00)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, DateFrom, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx01, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx02 - Footer_posx.pomx01)
        If TimeFrom <> "00:00" Then
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, TimeFrom, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx02, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx03 - Footer_posx.pomx02)
        End If
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, DateTo, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx03, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx04 - Footer_posx.pomx03)
        If TimeTo <> "00:00" Then
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, TimeTo, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx04, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx05 - Footer_posx.pomx04)
        End If
        If sel_menge > 0 Then
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, sel_menge.ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx05, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx06 - Footer_posx.pomx05)
        End If
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, employee, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx06, posy + 3, eHorizontalAlignment.Center, Footer_posx.pomx08 - Footer_posx.pomx06)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, sel_material, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, Footer_posx.pomx08, posy + 3, eHorizontalAlignment.Left, 3)

        posy = posy + 15
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx09, posy))

        Return posy
    End Function
    Public Shared Function Print_FootLine(ByVal gfx As XGraphics,
                                          ByVal PdfOptions As XPdfFontOptions,
                                            ByVal posy As Double,
                                            ByVal Footer_posx As clsStructures.PdfPageFooterX,
                                            ByVal pen_line As XPen,
                                            ByVal SignatureFieldHeight As Integer,
                                            ByVal pageBorder As frmSalesConfirmation.PdfPageBorders
                                            ) As Double

        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx09, posy))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy + SignatureFieldHeight), New XPoint(Footer_posx.pomx09, posy + SignatureFieldHeight))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx00, posy + SignatureFieldHeight + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx07, posy), New XPoint(Footer_posx.pomx07, posy + SignatureFieldHeight))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + SignatureFieldHeight + 10))
        posy = posy + SignatureFieldHeight
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy + 10), New XPoint(Footer_posx.pomx09, posy + 10))
        Dim l1 As Double = (Footer_posx.pomx07 - Footer_posx.pomx00) / 3
        Dim l2 As Double = (Footer_posx.pomx09 - Footer_posx.pomx07) / 3
        Dim lx1_0 As Double = Footer_posx.pomx00
        Dim lx1_1 As Double = Footer_posx.pomx00 + l1
        Dim lx1_2 As Double = Footer_posx.pomx00 + 2 * l1
        Dim lx1_3 As Double = Footer_posx.pomx07
        Dim lx2_0 As Double = Footer_posx.pomx07
        Dim lx2_1 As Double = Footer_posx.pomx07 + l1
        Dim lx2_2 As Double = Footer_posx.pomx07 + 2 * l1
        Dim lx2_3 As Double = Footer_posx.pomx09

        Dim sfp As New clsStructures.SignatureFieldPosition
        sfp.x = pageBorder.page_left
        sfp.y = pageBorder.page_bottom - (posy - SignatureFieldHeight + 5)
        sfp.h = SignatureFieldHeight - 10
        sfp.w = 200
        HelperLocal.SignatureFieldPos = sfp

        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Digit. Signatur", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx1_0, posy + 1, eHorizontalAlignment.Center, lx1_1 - lx1_0)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Datum        Auftragnehmer / Kontaktperson".ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx1_1, posy + 1, eHorizontalAlignment.Center, lx1_2 - lx1_1)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Unterschrift", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx1_2, posy + 1, eHorizontalAlignment.Center, lx1_3 - lx1_2)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Datum", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx2_0, posy + 1, eHorizontalAlignment.Center, lx2_1 - lx2_0)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Auftraggeber / Kontaktperson".ToString, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx2_1, posy + 1, eHorizontalAlignment.Center, lx2_2 - lx2_1)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Unterschrift", New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx2_2, posy + 1, eHorizontalAlignment.Center, lx2_3 - lx2_2)

        Return posy
    End Function
    Public Shared Function Print_DirectedHoursHeadline(ByVal gfx As XGraphics,
                                                       ByVal PdfOptions As XPdfFontOptions,
                                                       ByVal posy As Double,
                                                       ByVal pen_line As XPen,
                                                       ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                                       ByVal Hours_posx As clsStructures.PdfPageDirectedHoursX,
                                                       ByVal PdfXPosWeekList As List(Of clsStructures.PdfXPosWeek)
                                                       ) As Double
        '!? Kopfzeile Stundenliste
        Dim posx As Double = 0
        Dim HeaderBottomY As Double = 116
        posy = 101
        gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, HeaderBottomY), New XPoint(pageBorder.page_right, HeaderBottomY))
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx00, 100), New XPoint(Hours_posx.pohx00, HeaderBottomY))
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx08, 100), New XPoint(Hours_posx.pohx08, HeaderBottomY))
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx01, 100), New XPoint(Hours_posx.pohx01, HeaderBottomY))
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx02, 100), New XPoint(Hours_posx.pohx02, HeaderBottomY))
        posx = Hours_posx.pohx00
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Nr.", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx01 - Hours_posx.pohx00)
        posx = Hours_posx.pohx01
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Name", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx02 - Hours_posx.pohx01)
        posx = Hours_posx.pohx02
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Qual.¹", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx03 - Hours_posx.pohx02)

        For Each Weekday As clsStructures.PdfXPosWeek In PdfXPosWeekList
            gfx.DrawLine(pen_line, New XPoint(Weekday.pos_0, 100), New XPoint(Weekday.pos_0, 116))
            gfx.DrawLine(pen_line, New XPoint(Weekday.pos_1, 108), New XPoint(Weekday.pos_1, 116))
            gfx.DrawLine(pen_line, New XPoint(Weekday.pos_2, 100), New XPoint(Weekday.pos_2, 116))
            gfx.DrawLine(pen_line, New XPoint(Weekday.pos_3, 100), New XPoint(Weekday.pos_3, 116))
            gfx.DrawLine(pen_line, New XPoint(Weekday.pos_0, 108), New XPoint(Weekday.pos_2, 108))

            posx = Weekday.pos_0
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Weekday.weekday, New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Center, Weekday.pos_2 - Weekday.pos_0)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "von", New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy + 8, eHorizontalAlignment.Center, Weekday.pos_1 - Weekday.pos_0)
            posx = Weekday.pos_1
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "bis", New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy + 8, eHorizontalAlignment.Center, Weekday.pos_2 - Weekday.pos_1)
            posx = Weekday.pos_2
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Std.", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Center, Weekday.pos_3 - Weekday.pos_2)
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "ges.", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 8, eHorizontalAlignment.Center, Weekday.pos_3 - Weekday.pos_2)
        Next

        '? Allgemein
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx05, 100), New XPoint(Hours_posx.pohx05, 116))
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx06, 100), New XPoint(Hours_posx.pohx06, 116))
        gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx07, 100), New XPoint(Hours_posx.pohx07, 116))
        posx = Hours_posx.pohx04
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Gesamt", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx05 - Hours_posx.pohx04)
        posx = Hours_posx.pohx05
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Std.", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Center, Hours_posx.pohx06 - Hours_posx.pohx05)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Zusch", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 8, eHorizontalAlignment.Center, Hours_posx.pohx06 - Hours_posx.pohx05)
        posx = Hours_posx.pohx06
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Zuschl.", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Center, Hours_posx.pohx07 - Hours_posx.pohx06)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "in %³", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 8, eHorizontalAlignment.Center, Hours_posx.pohx07 - Hours_posx.pohx06)
        posx = Hours_posx.pohx07
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "AÜG/Sub", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy, eHorizontalAlignment.Center, pageBorder.page_right - Hours_posx.pohx07)
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Bemerkung", New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 8, eHorizontalAlignment.Center, pageBorder.page_right - Hours_posx.pohx07)


        Return HeaderBottomY
    End Function
    Public Shared Function Print_DirectedHourLine(ByVal gfx As XGraphics,
                                                  ByVal PdfOptions As XPdfFontOptions,
                                                  ByVal posy As Double,
                                                  ByVal Footer_posx As clsStructures.PdfPageFooterX,
                                                  ByVal pen_line As XPen,
                                                  ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                                  ByVal Hours_posx As clsStructures.PdfPageDirectedHoursX,
                                                  ByVal PdfXPosWeekList As List(Of clsStructures.PdfXPosWeek),
                                                  ByVal PdfPageDirectedHour As clsStructures.PdfPageDirectedHoursList,
                                                  ByVal counter As Integer,
                                                  ByVal WeekTotalHours As Double
                                                  ) As clsStructures.PdfDirectedHoursReturn
        Try
            Dim LargeLineHeight As Double = 20
            Dim posx As Double = 0
            '? Allgemein
            gfx.DrawLine(pen_line, New XPoint(pageBorder.page_left, posy + LargeLineHeight), New XPoint(pageBorder.page_right, posy + LargeLineHeight))
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx00, posy), New XPoint(Hours_posx.pohx00, posy + LargeLineHeight))
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx08, posy), New XPoint(Hours_posx.pohx08, posy + LargeLineHeight))
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx01, posy), New XPoint(Hours_posx.pohx01, posy + LargeLineHeight))
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx02, posy), New XPoint(Hours_posx.pohx02, posy + LargeLineHeight))
            posx = Hours_posx.pohx00
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, counter.ToString, New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx01 - Hours_posx.pohx00)
            posx = Hours_posx.pohx01
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Helper_Convert.ConvertToString(PdfPageDirectedHour.employee_name, False, ""), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx02 - Hours_posx.pohx01)
            posx = Hours_posx.pohx02
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Helper_Convert.ConvertToString(PdfPageDirectedHour.qualification, False, ""), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + 4, eHorizontalAlignment.Center, Hours_posx.pohx03 - Hours_posx.pohx02)

            Dim textsize As XSize = gfx.MeasureString("QQQ", New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions))
            Dim offy_v As Double = ((LargeLineHeight / 2) - textsize.Height) / 2
            Dim offy_n As Double = (LargeLineHeight / 2) + offy_v
            Dim offy_h As Double = (LargeLineHeight - textsize.Height) / 2

            For Each WeekWeekday As clsStructures.PdfXPosWeek In PdfXPosWeekList
                gfx.DrawLine(pen_line, New XPoint(WeekWeekday.pos_0, posy), New XPoint(WeekWeekday.pos_0, posy + LargeLineHeight))
                gfx.DrawLine(pen_line, New XPoint(WeekWeekday.pos_1, posy), New XPoint(WeekWeekday.pos_1, posy + LargeLineHeight))
                gfx.DrawLine(pen_line, New XPoint(WeekWeekday.pos_2, posy), New XPoint(WeekWeekday.pos_2, posy + LargeLineHeight))
                gfx.DrawLine(pen_line, New XPoint(WeekWeekday.pos_3, posy), New XPoint(WeekWeekday.pos_3, posy + LargeLineHeight))
                gfx.DrawLine(pen_line, New XPoint(WeekWeekday.pos_0, posy + LargeLineHeight / 2), New XPoint(WeekWeekday.pos_2, posy + LargeLineHeight / 2))

                Dim v_from As String = ""
                Dim n_from As String = ""
                Dim v_to As String = ""
                Dim n_to As String = ""
                Dim dayhour As Double = 0

                If Not IsNothing(PdfPageDirectedHour.DaylyHour) Then
                    v_from = Helper_Convert.ConvertToString(PdfPageDirectedHour.DaylyHour(WeekWeekday.day_id).v_from, False, "")
                    n_from = Helper_Convert.ConvertToString(PdfPageDirectedHour.DaylyHour(WeekWeekday.day_id).n_from, False, "")
                    v_to = Helper_Convert.ConvertToString(PdfPageDirectedHour.DaylyHour(WeekWeekday.day_id).v_to, False, "")
                    n_to = Helper_Convert.ConvertToString(PdfPageDirectedHour.DaylyHour(WeekWeekday.day_id).n_to, False, "")
                    dayhour = Helper_Convert.ConvertToDouble(PdfPageDirectedHour.DaylyHour(WeekWeekday.day_id).hour, 0)
                End If

                posx = WeekWeekday.pos_0
                If Not v_from = "00:00" Then
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, v_from, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy + offy_v, eHorizontalAlignment.Center, WeekWeekday.pos_1 - WeekWeekday.pos_0)
                End If
                If Not n_from = "00:00" Then
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, n_from, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy + offy_n, eHorizontalAlignment.Center, WeekWeekday.pos_1 - WeekWeekday.pos_0)
                End If
                posx = WeekWeekday.pos_1
                If Not v_to = "00:00" Then
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, v_to, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy + offy_v, eHorizontalAlignment.Center, WeekWeekday.pos_2 - WeekWeekday.pos_1)
                End If
                If Not n_to = "00:00" Then
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, n_to, New XFont("Verdana", 5, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, posx, posy + offy_n, eHorizontalAlignment.Center, WeekWeekday.pos_2 - WeekWeekday.pos_1)
                End If
                posx = WeekWeekday.pos_2
                If dayhour > 0 Then
                    Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, dayhour.ToString("0.00"), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, posx, posy + offy_h, eHorizontalAlignment.Center, WeekWeekday.pos_3 - WeekWeekday.pos_2)
                    PdfPageDirectedHour.DaysTotalHours = PdfPageDirectedHour.DaysTotalHours + dayhour
                End If
                'po_end = WeekWeekday.pos_3
            Next
            WeekTotalHours = WeekTotalHours + Helper_Convert.ConvertToDouble(PdfPageDirectedHour.DaysTotalHours, 0)
            posx = Hours_posx.pohx04

            If PdfPageDirectedHour.DaysTotalHours > 0 Then
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, PdfPageDirectedHour.DaysTotalHours.ToString("0.00"), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Hours_posx.pohx04, posy + offy_h, eHorizontalAlignment.Center, Hours_posx.pohx05 - Hours_posx.pohx04)
            End If
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx05, posy), New XPoint(Hours_posx.pohx05, posy + LargeLineHeight))
            If Helper_Convert.ConvertToDouble(PdfPageDirectedHour.hourly_addition, 0) > 0 Then
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, PdfPageDirectedHour.hourly_addition.ToString("0.00"), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Hours_posx.pohx05, posy + offy_h, eHorizontalAlignment.Center, Hours_posx.pohx06 - Hours_posx.pohx05)
            End If
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx06, posy), New XPoint(Hours_posx.pohx06, posy + LargeLineHeight))
            If Helper_Convert.ConvertToDouble(PdfPageDirectedHour.percent_addition, 0) > 0 Then
                Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, PdfPageDirectedHour.percent_addition.ToString("0.00"), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Hours_posx.pohx06, posy + offy_h, eHorizontalAlignment.Center, Hours_posx.pohx07 - Hours_posx.pohx06)
            End If
            gfx.DrawLine(pen_line, New XPoint(Hours_posx.pohx07, posy), New XPoint(Hours_posx.pohx07, posy + LargeLineHeight))
            Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Helper_Convert.ConvertToString(PdfPageDirectedHour.comment, False, ""), New XFont("Verdana", 5, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Hours_posx.pohx07, posy + offy_h, eHorizontalAlignment.Center, pageBorder.page_right - Hours_posx.pohx07)
            posy = posy + LargeLineHeight

            Dim RetVal As New clsStructures.PdfDirectedHoursReturn
            RetVal.posy = posy
            RetVal.WeekTotalHours = WeekTotalHours
            Return RetVal

        Catch ex As Exception

            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Function
    Public Shared Function Print_DirectedHourFootLine(ByVal gfx As XGraphics,
                                                      ByVal PdfOptions As XPdfFontOptions,
                                                      ByVal posy As Double,
                                                      ByVal Footer_posx As clsStructures.PdfPageFooterX,
                                                      ByVal pen_line As XPen,
                                                      ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                                      ByVal Hours_posx As clsStructures.PdfPageDirectedHoursX,
                                                      ByVal PdfXPosWeekList As List(Of clsStructures.PdfXPosWeek),
                                                      ByVal WeekTotalHours As Double,
                                                      ByVal WorkDescription As String
                                                      ) As Double
        Dim Weekday1 As clsStructures.PdfXPosWeek = PdfXPosWeekList(2)
        Dim Weekday2 As clsStructures.PdfXPosWeek = PdfXPosWeekList(6)
        Dim Text As String = ""


        Dim Brush As XSolidBrush = New XSolidBrush(XColor.FromKnownColor(XKnownColor.Gainsboro))
        gfx.DrawRectangle(pen_line, Brush, New XRect(pageBorder.page_left, posy, Weekday1.pos_1 - pageBorder.page_left, 33))
        gfx.DrawRectangle(pen_line, Brush, New XRect(Weekday1.pos_1, posy, Weekday2.pos_1 - Weekday1.pos_1, 13))
        Text = "Sonstiges:    (Eingesetzte Maschinen, Geräte, geliefertes Material, ....)"
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, pageBorder.page_left, posy + 11, eHorizontalAlignment.Center, Weekday1.pos_1 - pageBorder.page_left)
        Text = "ohne Bedienpersonal"
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, Text, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, pageBorder.page_left, posy + 21, eHorizontalAlignment.Center, Weekday1.pos_1 - pageBorder.page_left)
        Dim Brush1 As XSolidBrush = New XSolidBrush()
        'gfx.DrawRectangle(pen_line, Brush1, New XRect(Weekday1.pos_1, posy, Weekday2.pos_1 - Weekday1.pos_1, 13))
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Leistungsbeschreibung:", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Weekday1.pos_1, posy + 4, eHorizontalAlignment.Left, 5)
        gfx.DrawRectangle(pen_line, Brush1, New XRect(Weekday2.pos_1, posy, Hours_posx.pohx04 - Weekday2.pos_1, 13))
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Gesamt:", New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Weekday2.pos_1, posy + 2, eHorizontalAlignment.Center, Hours_posx.pohx04 - Weekday2.pos_1)
        gfx.DrawRectangle(pen_line, Brush1, New XRect(Hours_posx.pohx04, posy, Hours_posx.pohx05 - Hours_posx.pohx04, 13))
        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, WeekTotalHours.ToString("0.00"), New XFont("Verdana", 6, XFontStyleEx.Bold, PdfOptions), XBrushes.Black, Hours_posx.pohx04, posy + 2, eHorizontalAlignment.Center, Hours_posx.pohx05 - Hours_posx.pohx04)
        gfx.DrawRectangle(pen_line, Brush1, New XRect(Hours_posx.pohx05, posy, pageBorder.page_right - Hours_posx.pohx05, 13))

        Dim tf As XTextFormatter = New XTextFormatter(gfx)
        tf.DrawString(WorkDescription, New XFont("Verdana", 6, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, New XRect(Weekday1.pos_1 + 3, posy + 13 + 1, pageBorder.page_right - Weekday1.pos_1 - 6, 20 - 2), XStringFormats.TopLeft)

        Dim point0 As XPoint = New XPoint(CInt(Weekday2.pos_1), CInt(posy + 13))
        Dim point1 As XPoint = New XPoint(CInt(pageBorder.page_right), CInt(posy + 13))
        Dim point2 As XPoint = New XPoint(CInt(pageBorder.page_right), CInt(posy + 33))
        Dim point3 As XPoint = New XPoint(CInt(Weekday1.pos_1), CInt(posy + 33))
        Dim point4 As XPoint = New XPoint(CInt(Weekday1.pos_1), CInt(posy + 13))

        gfx.DrawLine(pen_line, point1, point2)
        gfx.DrawLine(pen_line, point2, point3)

        posy += 33


        Return posy
    End Function
    Public Shared Function Print_FootLineNextPage(ByVal gfx As XGraphics,
                                                  ByVal PdfOptions As XPdfFontOptions,
                                            ByVal posy As Double,
                                            ByVal Footer_posx As clsStructures.PdfPageFooterX,
                                            ByVal pen_line As XPen,
                                            ByVal SignatureFieldHeight As Integer,
                                            ByVal pageBorder As frmSalesConfirmation.PdfPageBorders,
                                            ByVal pageNumber As Integer
                                            ) As Double

        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx09, posy))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy), New XPoint(Footer_posx.pomx00, posy + SignatureFieldHeight + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx09, posy), New XPoint(Footer_posx.pomx09, posy + SignatureFieldHeight + 10))
        gfx.DrawLine(pen_line, New XPoint(Footer_posx.pomx00, posy + SignatureFieldHeight + 10), New XPoint(Footer_posx.pomx09, posy + SignatureFieldHeight + 10))

        Dim l1 As Double = (Footer_posx.pomx07 - Footer_posx.pomx00) / 3
        Dim l2 As Double = (Footer_posx.pomx09 - Footer_posx.pomx07) / 3
        Dim lx1_0 As Double = Footer_posx.pomx00
        Dim lx1_1 As Double = Footer_posx.pomx00 + l1
        Dim lx1_2 As Double = Footer_posx.pomx00 + 2 * l1
        Dim lx1_3 As Double = Footer_posx.pomx07
        Dim lx2_0 As Double = Footer_posx.pomx07
        Dim lx2_1 As Double = Footer_posx.pomx07 + l1
        Dim lx2_2 As Double = Footer_posx.pomx07 + 2 * l1
        Dim lx2_3 As Double = Footer_posx.pomx09

        Dim sfp As New clsStructures.SignatureFieldPosition
        sfp.x = pageBorder.page_left
        sfp.y = pageBorder.page_bottom - (posy - SignatureFieldHeight + 5)
        sfp.h = SignatureFieldHeight - 10
        sfp.w = 200
        HelperLocal.SignatureFieldPos = sfp

        Call HelperLocal.PdfSharp_DrawString(gfx, PdfOptions, "Fortsetzung siehe Seite " & (pageNumber + 1).ToString, New XFont("Verdana", 16, XFontStyleEx.Regular, PdfOptions), XBrushes.Black, lx1_0 + 60, posy + 15, eHorizontalAlignment.Center, lx1_1 - lx1_0)

        Return posy
    End Function

    Private Shared _closeWaitForm As Boolean
    Friend Shared WriteOnly Property CloseWaitForm() As Boolean
        Set(ByVal value As Boolean)
            _closeWaitForm = value
            If _closeWaitForm Then
                Call Task_EndWait()
                _closeWaitForm = False
            End If
        End Set
    End Property
    Private Shared Sub Task_EndWait()
        Using FormMain As New frmMain
            If frmStartWait.InvokeRequired Then
                frmStartWait.BeginInvoke(New System.Action(Sub()
                                                               frmStartWait.Close()
                                                           End Sub))
            Else
                frmStartWait.Close()
            End If
            FormMain.Activate()
        End Using
    End Sub

    Private Shared ReadOnly frmStartWait As New frmWait
    Private Shared Sub Task_StartWait(ByVal Optional ParentWindow As Form = Nothing)
        Try
            Using FormMain As New frmMain
                If HelperLocal.FormIsLoaded("frmStartWait") Then
                    frmStartWait.Close()
                End If
                If IsNothing(ParentWindow) Then
                    frmStartWait.DefParentForm = FormMain
                Else
                    frmStartWait.DefParentForm = ParentWindow
                End If
                frmStartWait.StatusText = MainProgram.clsMain.FrmWaitText
                frmStartWait.ShowDialog()
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Friend Shared Sub OpenMdiForm(ByVal SourceButton As ButtonItem,
                                  ByVal MdiParent As Form,
                                  ByVal Form2Open As Form,
                                  ByVal FrmWaitText As String,
                                  ByVal AsDialog As Boolean)
        Dim StartWaitThread As New Thread(AddressOf Task_StartWait)
        Try
            If AsDialog Then
                'Helper_Invoke.Invoke_ButtonItem_Enabled(SourceButton, False)
                Using FormMain As New frmMain
                    Form2Open.ShowDialog(FormMain)
                End Using

            Else
                'Helper_Invoke.Invoke_ButtonItem_Enabled(SourceButton, False)
                StartWaitThread.SetApartmentState(ApartmentState.STA)
                StartWaitThread.Name = "StartWaitThread"
                MainProgram.clsMain.FrmWaitText = FrmWaitText
                CloseWaitForm = False
                StartWaitThread.Start()
                Form2Open.MdiParent = MdiParent
                Form2Open.Show()
                Form2Open.WindowState = FormWindowState.Maximized
            End If
            Helper.CloseOtherMdiForms(Form2Open.Name, MdiParent)
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

#Region "iTextSharp PDF signieren"
    'Public Shared Function SignWithThisCert(ByVal UnsignedPDFfilename As String, ByVal SignedPDFfilename As String, ByVal CertFilename As String, ByVal SetPdfSignature As SetPdfSignatureDef) As String
    '    Dim Cert As New X509Certificate2
    '    Dim GoOn As Boolean = False
    '    Dim certP As String = ""
    '    Dim secstr As New SecureString
    '    Try
    '        Do
    '            Application.DoEvents()
    '            Try
    '                If Not IsNothing(frmMain.PwdCache) Then
    '                    frmMain.CertificatePassword = frmMain.PwdCache
    '                End If
    '                certP = frmMain.CertificatePassword
    '                secstr = convertToSecureString(certP)
    '                Cert = New X509Certificate2(CertFilename, secstr)
    '                If Not IsNothing(certP) Then
    '                    frmMain.PwdCache = certP
    '                End If

    '                GoOn = True
    '            Catch ex As Exception
    '                a = ex.Data
    '                Dim hresult As Integer = ex.HResult
    '                If hresult = -2147024810 AndAlso ex.Message.Contains("Das angegebene Netzwerkkennwort ist falsch") Then
    '                    Using dlg_frmPasswordinput As New frmPasswordInput
    '                        dlg_frmPasswordinput.InfoText = "Bitte geben sie hier das Passwort für die digitale Signatur ein:"
    '                        If Not IsNothing(frmMain.CertificatePassword) Then
    '                            dlg_frmPasswordinput.Password = frmMain.CertificatePassword
    '                        End If
    '                        Dim result = dlg_frmPasswordinput.ShowDialog()
    '                        If result = DialogResult.OK Then
    '                            frmMain.CertificatePassword = dlg_frmPasswordinput.Password
    '                            frmMain.PwdCache = dlg_frmPasswordinput.Password
    '                            a = dlg_frmPasswordinput.Password
    '                            b = frmMain.CertificatePassword
    '                        Else
    '                            Return ""
    '                            Exit Function
    '                        End If
    '                    End Using

    '                    GoOn = False
    '                Else
    '                    'Stop
    '                    MessageBoxEx.Show("Es ist ein Fehler bei der Zertifikatsprüfung aufgetreten." & Environment.NewLine & "Fehlernummer: " & hresult.ToString & Environment.NewLine & "Message: " & ex.Message & Environment.NewLine & Environment.NewLine & "Es wird versucht, das Programm weiter auszuführen.", "Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '                    Return Nothing
    '                    Exit Function
    '                    'End
    '                End If
    '            End Try
    '            If GoOn Then Exit Do
    '        Loop

    '        Dim ms As MemoryStream = New MemoryStream(Cert.RawData)

    '        Dim Certificate As String = "Certificate.cer"
    '        Dim cert1 As X509Certificate = New X509Certificate(Certificate)
    '        Dim resultsTrue As String = cert1.ToString(True)
    '        Console.WriteLine(resultsTrue)
    '        Dim resultsFalse As String = cert1.ToString(False)
    '        Console.WriteLine(resultsFalse)

    '        Dim bcCert As Org.BouncyCastle.X509.X509Certificate = New Org.BouncyCastle.X509.X509Certificate(Org.BouncyCastle.Asn1.X509.X509CertificateStructure.GetInstance(New Org.BouncyCastle.Asn1.Asn1InputStream(ms).ReadObject()))
    '        Dim chain() As Org.BouncyCastle.X509.X509Certificate = New Org.BouncyCastle.X509.X509Certificate(1) {}
    '        'Dim bcCert As  System.Security.Cryptography.X509Certificates.X509Certificate = New System.Security.Cryptography.X509Certificates.(Org.BouncyCastle.Asn1.X509.X509CertificateStructure.GetInstance(New Org.BouncyCastle.Asn1.Asn1InputStream(ms).ReadObject()))
    '        'Dim chain() As System.Security.Cryptography.X509Certificates.X509Certificate = New System.Security.Cryptography.X509Certificates.(1) {}
    '        chain(0) = bcCert

    '        If File.Exists(SignedPDFfilename) Then
    '            Try
    '                File.Delete(SignedPDFfilename)
    '            Catch ex As Exception
    '                MessageBoxEx.Show("Es ist bereits ein signiertes PDF mit dem Namen " & Environment.NewLine & Environment.NewLine & SignedPDFfilename & Environment.NewLine & Environment.NewLine & " vorhanden.", "PDF-Signierung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                Return ""
    '                Exit Function
    '            End Try
    '        End If
    '        Dim reader As PdfReader = New PdfReader(UnsignedPDFfilename)
    '        Dim Stamper As PdfStamper = PdfStamper.CreateSignature(reader, New FileStream(SignedPDFfilename, FileMode.CreateNew), PdfWriter.VERSION_1_6)
    '        Dim SignatureAppearance As PdfSignatureAppearance = Stamper.SignatureAppearance

    '        'Dim pageDict As iTextSharp.text.pdf.PdfDictionary = reader.NumberOfPages
    '        Dim pageDict As iTextSharp.text.pdf.PdfDictionary = reader.GetPageN(1)
    '        'Dim pageDict As iTextSharp.text.pdf.PdfDictionary = reader.GetPageN(NumPages)
    '        Dim userUnit As iTextSharp.text.pdf.PdfNumber = pageDict.GetAsNumber(iTextSharp.text.pdf.PdfName.USERUNIT)

    '        'a = iTextSharp.text.Utilities.MillimetersToPoints(SetPdfSignature.Rectangle_Y + SetPdfSignature.Rectangle_H)
    '        'b = iTextSharp.text.Utilities.PointsToMillimeters(reader.GetPageSize(1).Height - SetPdfSignature.Rectangle_Y)

    '        'a = reader.GetPageSize(1).Height
    '        'b = reader.GetPageSize(1).Width

    '        Dim ul_x As Single = 0
    '        Dim ul_y As Single = 0
    '        Dim or_x As Single = 0
    '        Dim or_y As Single = 0

    '        ul_x = CSng(HelperLocal.SignatureFieldPos.x)
    '        ul_y = CSng(HelperLocal.SignatureFieldPos.y + HelperLocal.SignatureFieldPos.h)

    '        or_x = CSng(HelperLocal.SignatureFieldPos.x + HelperLocal.SignatureFieldPos.w)
    '        or_y = CSng(HelperLocal.SignatureFieldPos.y)

    '        Dim rect As iTextSharp.text.Rectangle = New iTextSharp.text.Rectangle(ul_x, ul_y, or_x, or_y)
    '        rect.Border = iTextSharp.text.Rectangle.BOX
    '        rect.BorderWidth = 2
    '        rect.BorderColor = New iTextSharp.text.Color(0, 0, 0)

    '        Dim SignWithImage As Boolean = True

    '        Dim img As Image = frmChangePassword.CompanyInfo.CompanyLogo
    '        Dim iImage As iTextSharp.text.Image = Nothing
    '        Dim LogoTempFile As String = HelperLocal.GetTempPath & "CompanyLogo.jpg"

    '        If File.Exists(LogoTempFile) Then
    '            Using inputImageStream As Stream = New FileStream(LogoTempFile, FileMode.Open, FileAccess.Read, FileShare.Read)
    '                iImage = iTextSharp.text.Image.GetInstance(inputImageStream)
    '            End Using

    '        End If

    '        Dim NumPages As Integer = reader.NumberOfPages

    '        If File.Exists(LogoTempFile) AndAlso SignWithImage Then
    '            With SignatureAppearance
    '                .SetVisibleSignature(rect, NumPages, Nothing)
    '                .SignDate = DateTime.Now
    '                .SetCrypto(Nothing, chain, Nothing, Nothing)
    '                '.Reason = ""    'SetPdfSignature.Reason
    '                '.Location = ""    'SetPdfSignature.Location
    '                .Acro6Layers = True
    '                .SignatureGraphic = iImage
    '                .Render = PdfSignatureAppearance.SignatureRender.GraphicAndDescription
    '            End With
    '        Else
    '            With SignatureAppearance
    '                .SetVisibleSignature(rect, NumPages, Nothing)
    '                .SignDate = DateTime.Now
    '                .SetCrypto(Nothing, chain, Nothing, Nothing)
    '                '.Reason = ""    'SetPdfSignature.Reason
    '                '.Location = ""    'SetPdfSignature.Location
    '                .Acro6Layers = True
    '                .Render = PdfSignatureAppearance.SignatureRender.Description
    '            End With
    '        End If

    '        Dim dic As PdfSignature = New PdfSignature(iTextSharp.text.pdf.PdfName.ADOBE_PPKLITE, iTextSharp.text.pdf.PdfName.ADBE_PKCS7_DETACHED)
    '        With dic
    '            .Date = New iTextSharp.text.pdf.PdfDate(SignatureAppearance.SignDate)
    '            .Name = PdfPKCS7.GetSubjectFields(chain(0)).GetField("CN")
    '            If (SignatureAppearance.Reason <> "") Then
    '                .Reason = SignatureAppearance.Reason
    '            End If
    '            If (SignatureAppearance.Location <> "") Then
    '                .Location = SignatureAppearance.Location
    '            End If
    '        End With
    '        SignatureAppearance.CryptoDictionary = dic
    '        Dim csize As Integer = 4000
    '        Dim exc As Hashtable = New Hashtable()
    '        exc(iTextSharp.text.pdf.PdfName.CONTENTS) = csize * 2 + 2
    '        SignatureAppearance.PreClose(exc)
    '        Dim s As Stream = SignatureAppearance.RangeStream
    '        Dim ss As MemoryStream = New MemoryStream()
    '        Dim read As Integer = 0
    '        Dim buff As Byte() = New Byte(8191) {}
    '        read = s.Read(buff, 0, 8192)
    '        While ((read) > 0)
    '            ss.Write(buff, 0, read)
    '            read = s.Read(buff, 0, 8192)
    '        End While
    '        Dim pk() As Byte = SignMsg(ss.ToArray(), Cert, True)
    '        Dim outc As Byte() = New Byte(csize - 1) {}
    '        Dim dic2 As iTextSharp.text.pdf.PdfDictionary = New iTextSharp.text.pdf.PdfDictionary()

    '        Array.Copy(pk, 0, outc, 0, pk.Length)

    '        dic2.Put(iTextSharp.text.pdf.PdfName.CONTENTS, New iTextSharp.text.pdf.PdfString(outc).SetHexWriting(True))

    '        SignatureAppearance.Close(dic2)
    '        SignatureAppearance = Nothing
    '        reader.Close()
    '        reader = Nothing
    '        a = Stamper
    '        'Stamper.Close()
    '        Stamper = Nothing


    '        Return SignedPDFfilename
    '    Catch ex As Exception
    '        call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
    '        If Helper.IsIDE() Then Stop
    '        Return ""
    '    End Try
    'End Function
    'Public Shared Function SignMsg(ByVal msg As Byte(), ByVal signerCert As X509Certificate2, ByVal detached As Boolean) As Byte()
    '    ' Place message in a ContentInfo object. This is required to build a SignedCms object. 
    '    Dim contentInfo As ContentInfo = New Cryptography.Pkcs.ContentInfo(msg)
    '    ' Instantiate SignedCms object with the ContentInfo above. Has default SubjectIdentifierType IssuerAndSerialNumber.
    '    Dim signedCms As SignedCms = New SignedCms(contentInfo, detached)
    '    ' Formulate a CmsSigner object for the signer.
    '    Dim cmsSigner As CmsSigner = New CmsSigner(signerCert)
    '    Try
    '        ' Include the following line if the top certificate in the smartcard is not in the trusted list.
    '        cmsSigner.IncludeOption = X509IncludeOption.EndCertOnly
    '        ' Sign the CMS/PKCS #7 message. The second argument is needed to ask for the pin.
    '        signedCms.ComputeSignature(cmsSigner, False)
    '    Catch ex As Exception
    '        call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
    '        If Helper.IsIDE() Then Stop
    '    End Try
    '    ' Encode the CMS/PKCS #7 message.
    '    Return signedCms.Encode()
    'End Function

#End Region
#Region "iText PDF signieren"
    Private Shared Function convertToSecureString(ByVal strPassword As String) As SecureString
        Dim secureStr As SecureString = New SecureString()
        Dim value As SecureString = secureStr
        If strPassword.Length > 0 Then
            For Each charVal As Char In strPassword.ToCharArray()
                value.AppendChar(charVal)
            Next
        End If
        Return value
    End Function
    Private Shared Function readPrivateKey(ByVal privateKeyFileName As String) As AsymmetricKeyParameter
        Dim key As AsymmetricKeyParameter

        Using reader As StreamReader = File.OpenText(privateKeyFileName)
            Dim pemReader As Org.BouncyCastle.OpenSsl.PemReader = New Org.BouncyCastle.OpenSsl.PemReader(reader)
            key = CType(pemReader.ReadObject(), Org.BouncyCastle.Crypto.AsymmetricKeyParameter)
            'key = CType(pemReader.ReadObject(), IPrivateKey)
        End Using

        Return key
    End Function
    'Private Shared Function readPrivateKey(ByVal privateKeyFileName As String) As IPrivateKey   'Org.BouncyCastle.Crypto.AsymmetricKeyParameter
    '    Dim key As IPrivateKey 'Org.BouncyCastle.Crypto.AsymmetricKeyParameter

    '    Using reader = File.OpenText(privateKeyFileName)
    '        Dim pemReader As Org.BouncyCastle.OpenSsl.PemReader = New Org.BouncyCastle.OpenSsl.PemReader(reader)
    '        'key = CType(pemReader.ReadObject(), Org.BouncyCastle.Crypto.AsymmetricKeyParameter)
    '        key = CType(pemReader.ReadObject(), IPrivateKey)
    '    End Using

    '    Return key
    'End Function
    'Friend Shared Function SignWithThisCert1(ByVal UnsignedPDFfilename As String, ByVal SignedPDFfilename As String, ByVal CertFilename As String, ByVal SetPdfSignature As SetPdfSignatureDef) As String
    '    Dim isAppendMode As Boolean = False
    '    'Dim dest As String = "signtest.pdf"
    '    'Dim UnsignedPDFfilename As String = "test.pdf"
    '    Dim certificationLevel As Integer = 1
    '    Dim reason As String = "Test reason"
    '    Dim location As String = "Warsaw"
    '    Dim setReuseAppearance As Boolean = False
    '    Dim name As String = "Test name"
    '    Dim pk As IPrivateKey = readPrivateKey("privkey.pem")
    '    Dim cert As System.Security.Cryptography.X509Certificates.X509Certificate = New System.Security.Cryptography.X509Certificates.X509Certificate("fullchain.pem")
    '    Dim signatureCert As X509Certificate2 = New X509Certificate2(cert)
    '    Dim bcCert As IX509Certificate = New IX509CertificateParser().ReadCertificate(cert.GetRawCertData())
    '    Dim chain As IX509Certificate() = New IX509Certificate(0) {bcCert}
    '    Dim reader As PdfReader = New PdfReader(UnsignedPDFfilename)
    '    Dim properties As StampingProperties = New StampingProperties()

    '    If isAppendMode Then
    '        properties.UseAppendMode()
    '    End If

    '    Dim signer As PdfSigner = New PdfSigner(reader, New FileStream(SignedPDFfilename, FileMode.Create), New StampingProperties())
    '    signer.SetCertificationLevel(certificationLevel)
    '    Dim appearance As PdfSignatureAppearance = signer.GetSignatureAppearance().SetReason(reason).SetLocation(location).SetReuseAppearance(setReuseAppearance)
    '    signer.SetFieldName(name)
    '    Dim pks As IExternalSignature = New PrivateKeySignature(pk, "SHA-512")
    '    signer.SignDetached(pks, chain, Nothing, Nothing, Nothing, 0, PdfSigner.CryptoStandard.CMS)

    '    Return ""
    'End Function



    Friend Shared Function SignWithThisCert(ByVal UnsignedPDFfilename As String,
                                            ByVal SignedPDFfilename As String,
                                            ByVal CertFilename As String,
                                            ByVal SetPdfSignature As frmSalesConfirmation.SetPdfSignatureDef) As String

        Dim Cert As New X509Certificate2
        Dim GoOn As Boolean = False
        Dim certP As String = ""
        Dim secstr As New SecureString
        Dim PASSWORD As Char() = Nothing

        Try
            Do
                Application.DoEvents()
                Try
                    If Not IsNothing(MainProgram.clsMain.PwdCache) Then
                        MainProgram.clsMain.CertificatePassword = MainProgram.clsMain.PwdCache
                    End If
                    certP = MainProgram.clsMain.CertificatePassword
                    PASSWORD = certP.ToCharArray()
                    secstr = convertToSecureString(certP)
                    Cert = New X509Certificate2(CertFilename, secstr)
                    If Not IsNothing(certP) Then
                        MainProgram.clsMain.PwdCache = certP
                    End If

                    GoOn = True



                Catch ex As Exception
                    'a = ex.Data
                    Dim hresult As Integer = ex.HResult
                    If hresult = -2147024810 AndAlso ex.Message.Contains("Das angegebene Netzwerkkennwort ist falsch") Then
                        Using dlg_frmPasswordinput As New frmPasswordInput
                            dlg_frmPasswordinput.InfoText = "Bitte geben sie hier das Passwort für die digitale Signatur ein:"
                            If Not IsNothing(MainProgram.clsMain.CertificatePassword) Then
                                dlg_frmPasswordinput.Password = MainProgram.clsMain.CertificatePassword
                            End If
                            Dim result As DialogResult = dlg_frmPasswordinput.ShowDialog()
                            If result = DialogResult.OK Then
                                MainProgram.clsMain.CertificatePassword = dlg_frmPasswordinput.Password
                                MainProgram.clsMain.PwdCache = dlg_frmPasswordinput.Password
                                'a = dlg_frmPasswordinput.Password
                                'b = MainProgram.clsMain.CertificatePassword
                            Else
                                Return ""
                            End If
                        End Using

                        GoOn = False
                    Else
                        'Stop
                        MessageBoxEx.Show("Es ist ein Fehler bei der Zertifikatsprüfung aufgetreten." & Environment.NewLine & "Fehlernummer: " & hresult.ToString & Environment.NewLine & "Message: " & ex.Message & Environment.NewLine & Environment.NewLine & "Es wird versucht, das Programm weiter auszuführen.", "Fehler!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return Nothing
                        'End
                    End If
                End Try
                If GoOn Then Exit Do
            Loop

            Dim SRC As String = UnsignedPDFfilename
            Dim DOC_TO_SIGN As String = UnsignedPDFfilename
            Dim DEST As String = SignedPDFfilename
            Dim SIGNATURE_NAME As String = "Signature1"
            Dim CERT_PATH As String = CertFilename
            'Dim SRC As String = "hello.pdf"
            'Dim DOC_TO_SIGN As String = "signatureAddedUsingAppearance.pdf"
            'Dim DEST As String = "signSignatureAddedUsingAppearance.pdf"
            'Dim SIGNATURE_NAME As String = "Signature1"
            'dim PASSWORD As Char() = "password".ToCharArray()
            'Dim CERT_PATH As String = "YOUR_CERTIFICATE_PATH"

            'TODO: Create PDF signature DLL
            'Call Helper_cCrypt.CreateAndSignSignature(SRC, DOC_TO_SIGN, DEST, SIGNATURE_NAME, CERT_PATH, PASSWORD)

            SignedPDFfilename = UnsignedPDFfilename


        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try

        Return SignedPDFfilename
    End Function

#End Region


#Region "Email"
    Public Shared Sub SendMail(ByVal Recipient As clsStructures.MailRecipient,
                               ByVal MailSubject As String,
                               ByVal MailBodyHtml As String,
                               ByVal MailBodyText As String,
                               ByVal PathAttachment As List(Of String)
                               )

        Dim SMTP_RecipientAddress As String = ""
        Dim SMTP_RecipientName As String = ""
        Dim SMTP_CC As String = ""
        Dim SMTP_BCC As String = ""
        Dim SMTPCred As New Helper.SMTPCredentials
        Dim MsgRecipient As String = ""

        SMTP_RecipientAddress = Recipient.SMTP_RecipientAddress
        SMTP_RecipientName = Recipient.SMTP_RecipientName
        MsgRecipient = SMTP_RecipientName & "(" & SMTP_RecipientAddress & ")"
        Try
            If Not String.IsNullOrWhiteSpace(SMTP_RecipientAddress) AndAlso Not String.IsNullOrWhiteSpace(SMTP_RecipientAddress) Then
                Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_Password"), False, ""))
                SMTPCred.SMTP_Password = Helper_cCrypt.DecryptedString
                SMTPCred.SMTP_User = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_User"), False, "")
                SMTPCred.SMTP_Server = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_RelayServer"), False, "")
                SMTPCred.SMTP_NoSSL = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_NoSSL"), False)
                SMTPCred.SMTP_SSL = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SSL"), False)
                SMTPCred.SMTP_STARTTLS = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_STARTTLS"), False)
                SMTPCred.SMTP_SenderAddress = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SenderAddress"), False, "")
                SMTPCred.SMTP_SenderName = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SenderName"), False, "")
                SMTPCred.SMTP_RecipientAddress = SMTP_RecipientAddress
                SMTPCred.SMTP_RecipientName = SMTP_RecipientName
                SMTPCred.SMTP_CC = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_CC"), False, "")
                SMTPCred.SMTP_BCC = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_BCC"), False, "")
                SMTPCred.SMTP_NoSSL_Port = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_NoSSL_Port"), 0)
                SMTPCred.SMTP_SSL_Port = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_SSL_Port"), 0)
                SMTPCred.SMTP_STARTTLS_Port = Helper_Convert.ConvertToInteger(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "SMTP_STARTTLS_Port"), 0)

                Dim MailBodyTextStripped As String = MailBodyText.Replace(Environment.NewLine, Chr(10))

                Dim rb1 As Boolean = Helper.SendSystemEmailUniversal(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath, MailSubject, MailBodyTextStripped, MailBodyHtml, PathAttachment, SMTPCred)

                If Not rb1 Then
                    MessageBoxEx.Show("Die Email konnte nicht an " & MsgRecipient & " gesendet werden.", "Emailversand", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub

    Public Shared Function GetMailBodyCheck4Placeholder(ByVal MailOrder As frmSalesConfirmation.MailOrderPdf, ByVal purpose As String) As clsStructures.FilledMailBodys
        Dim RetVal As New clsStructures.FilledMailBodys
        Dim query_chlgmbc4p1p As String = ""
        Dim query_chlgmbc4p2p As String = ""
        Dim customer_id As Integer = 0

        Try
            If purpose = "reporting" Then
                RetVal.MailSubject = Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingSubject"), False, "")
                RetVal.MailBodyHtml = CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingBodyHtml", Helper.VarTypeEnu.Type_String))
                RetVal.MailBodyText = CStr(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Defaults", "MailReportingBodyText", Helper.VarTypeEnu.Type_String))

            Else

                Using chlgmbc4p1p As New clsDBconnect
                    Using chlgmbc4p2p As New clsDBconnect
                        If chlgmbc4p1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso chlgmbc4p2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                            query_chlgmbc4p1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_order_main & "` WHERE "
                            query_chlgmbc4p1p = query_chlgmbc4p1p & "`order_id` LIKE ?order_id? "
                            query_chlgmbc4p1p = query_chlgmbc4p1p & ";"
                            chlgmbc4p1p.cmd.CommandText = query_chlgmbc4p1p
                            chlgmbc4p1p.cmd.Parameters.Clear()
                            chlgmbc4p1p.cmd.Parameters.AddWithValue("?order_id?", MailOrder.order_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(chlgmbc4p1p))
                            Using reader_chlgmbc4p1p As MySqlDataReader = chlgmbc4p1p.cmd.ExecuteReader
                                While reader_chlgmbc4p1p.Read()
                                    Application.DoEvents()
                                    customer_id = Helper_Convert.ConvertToInteger(reader_chlgmbc4p1p("customer_id"), 0)
                                End While
                            End Using

                            query_chlgmbc4p1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_customers & "` WHERE "
                            query_chlgmbc4p1p = query_chlgmbc4p1p & "`customer_id` LIKE ?customer_id? "
                            query_chlgmbc4p1p = query_chlgmbc4p1p & ";"
                            chlgmbc4p1p.cmd.CommandText = query_chlgmbc4p1p
                            chlgmbc4p1p.cmd.Parameters.Clear()
                            chlgmbc4p1p.cmd.Parameters.AddWithValue("?customer_id?", customer_id)
                            'Debug.Print(clsHelperDB.ParameterQuery(chlgmbc4p1p))
                            Using reader_chlgmbc4p1p As MySqlDataReader = chlgmbc4p1p.cmd.ExecuteReader
                                While reader_chlgmbc4p1p.Read()
                                    Application.DoEvents()
                                    If purpose = "order" Then
                                        RetVal.MailSubject = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_order_subject"), False, "")
                                        RetVal.MailBodyHtml = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_order_body_html"), False, "")
                                        RetVal.MailBodyText = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_order_body_text"), False, "")
                                    ElseIf purpose = "orderconfirm" Then
                                        RetVal.MailSubject = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_orderconfirm_subject"), False, "")
                                        RetVal.MailBodyHtml = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_orderconfirm_body_html"), False, "")
                                        RetVal.MailBodyText = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_orderconfirm_body_text"), False, "")
                                    ElseIf purpose = "dldexport" Then
                                        RetVal.MailSubject = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_dldexport_subject"), False, "")
                                        RetVal.MailBodyHtml = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_dldexport_body_html"), False, "")
                                        RetVal.MailBodyText = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("mail_dldexport_body_text"), False, "")
                                    End If
                                End While
                            End Using

                            query_chlgmbc4p1p = "SELECT * FROM `" & clsDBconnectLocal.db_table_prost_mail_placeholder & "` "
                            query_chlgmbc4p1p = query_chlgmbc4p1p & ";"
                            chlgmbc4p1p.cmd.CommandText = query_chlgmbc4p1p
                            'Debug.Print(clsHelperDB.ParameterQuery(chlgmbc4p1p))
                            Using reader_chlgmbc4p1p As MySqlDataReader = chlgmbc4p1p.cmd.ExecuteReader
                                While reader_chlgmbc4p1p.Read()
                                    Application.DoEvents()
                                    Dim placeholder As New clsLoadLists.MailPlaceholder
                                    placeholder.placeholder = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("placeholder"), False, "")
                                    If RetVal.MailSubject.Contains(placeholder.placeholder) OrElse RetVal.MailBodyHtml.Contains(placeholder.placeholder) OrElse RetVal.MailBodyText.Contains(placeholder.placeholder) Then
                                        placeholder.id = Helper_Convert.ConvertToInteger(reader_chlgmbc4p1p("id"), 0)
                                        placeholder.name = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("name"), False, "")
                                        placeholder.placeholder = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("placeholder"), False, "")
                                        placeholder.tablename = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("tablename"), False, "")
                                        placeholder.tablefield1 = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("tablefield1"), False, "")
                                        placeholder.divider1 = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("divider1"), False, "")
                                        placeholder.tablefield2 = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("tablefield2"), False, "")
                                        placeholder.divider2 = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("divider2"), False, "")
                                        placeholder.tablefield3 = Helper_Convert.ConvertToString(reader_chlgmbc4p1p("tablefield3"), False, "")
                                        Dim replacement As String = ""
                                        If placeholder.tablename.Equals("code", StringComparison.CurrentCultureIgnoreCase) Then
                                            replacement = purpose
                                        Else
                                            query_chlgmbc4p2p = "SELECT * FROM `" & clsDBconnectLocal.db_prefix & "_" & placeholder.tablename & "` WHERE "
                                            query_chlgmbc4p2p = query_chlgmbc4p2p & "`order_id` LIKE ?order_id? "
                                            query_chlgmbc4p2p = query_chlgmbc4p2p & ";"
                                            chlgmbc4p2p.cmd.CommandText = query_chlgmbc4p2p
                                            chlgmbc4p2p.cmd.Parameters.Clear()
                                            chlgmbc4p2p.cmd.Parameters.AddWithValue("?order_id?", MailOrder.order_id)
                                            'Debug.Print(clsHelperDB.ParameterQuery(chlgmbc4p2p))
                                            Dim Val01 As String = ""
                                            Dim Val02 As String = ""
                                            Dim Val03 As String = ""
                                            Using reader_chlgmbc4p2p As MySqlDataReader = chlgmbc4p2p.cmd.ExecuteReader
                                                While reader_chlgmbc4p2p.Read()
                                                    Application.DoEvents()
                                                    If Not String.IsNullOrWhiteSpace(placeholder.tablefield1) Then
                                                        Val01 = Helper_Convert.ConvertToString(reader_chlgmbc4p2p(placeholder.tablefield1), False, "")
                                                    End If
                                                    If Not String.IsNullOrWhiteSpace(placeholder.tablefield2) Then
                                                        Val02 = Helper_Convert.ConvertToString(reader_chlgmbc4p2p(placeholder.tablefield2), False, "")
                                                    End If
                                                    If Not String.IsNullOrWhiteSpace(placeholder.tablefield3) Then
                                                        Val03 = Helper_Convert.ConvertToString(reader_chlgmbc4p2p(placeholder.tablefield3), False, "")
                                                    End If
                                                    replacement = String.Concat(Val01, placeholder.divider1, Val02, placeholder.divider2, Val03)
                                                End While
                                            End Using

                                        End If
                                        If Not String.IsNullOrWhiteSpace(replacement) Then
                                            RetVal.MailSubject = RetVal.MailSubject.Replace(placeholder.placeholder.Trim, replacement)
                                            RetVal.MailBodyText = RetVal.MailBodyText.Replace(placeholder.placeholder.Trim, replacement)
                                            RetVal.MailBodyHtml = RetVal.MailBodyHtml.Replace(placeholder.placeholder.Trim, replacement)
                                        End If

                                    End If
                                End While
                            End Using
                        End If
                    End Using
                End Using
            End If

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return RetVal
    End Function
#End Region

    Public Shared Function ComposePDFExport(ByVal document As PdfDocument,
                                            ByVal page As Pdf.PdfPage,
                                            ByVal Order As clsLoadLists.OrderData,
                                            ByVal CalWeek As String,
                                            ByVal WeekStart As Date,
                                            ByVal WeekEnd As Date,
                                            ByVal SignatureFieldHeight As Integer
                                            ) As Pdf.PdfPage

        Dim query_fmcpe1p As String = ""
        Dim query_fmcpe2p As String = ""
        Dim PdfPageDirectedHourList As New List(Of clsStructures.PdfPageDirectedHoursList)
        Dim PdfMaterialList As New List(Of clsStructures.PdfPageMaterialList)
        Dim pageBorder As New frmSalesConfirmation.PdfPageBorders
        Dim page_top As Double = 0
        Dim page_right As Double = 0
        Dim page_bottom As Double = 0
        Dim page_left As Double = 0
        Dim PageNumber As Integer = 1
        Dim Hours_posx As New clsStructures.PdfPageDirectedHoursX
        Dim Weekdays(6) As String
        Weekdays(0) = "Montag"
        Weekdays(1) = "Dienstag"
        Weekdays(2) = "Mittwoch"
        Weekdays(3) = "Donnerstag"
        Weekdays(4) = "Freitag"
        Weekdays(5) = "Samstag"
        Weekdays(6) = "Sonntag"
        Dim Footer_posx As New clsStructures.PdfPageFooterX
        Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)
        Dim FontSize_1 As Double = 5
        Dim FontSize_2 As Double = 6
        Dim FontSize_3 As Double = 8
        Dim FontSize_4 As Double = 10
        Dim FontSize_5 As Double = 12
        Dim FontSize_6 As Double = 14
        Dim FontSize_7 As Double = 16
        Dim FontSize_8 As Double = 20
        Dim FontSize_9 As Double = 24
        Dim FontBlock As XFont = New XFont("Verdana", FontSize_4, XFontStyleEx.Regular, PdfOptions)
        Dim posx As Double = 0
        Dim posy As Double = 0
        Dim offx As Double = 0
        Dim offy As Double = 0
        Dim pen_dot As XPen = New XPen(XColor.FromKnownColor(XKnownColor.Black), 1)
        pen_dot.DashStyle = XDashStyle.Dot
        Dim pen_line As XPen = New XPen(XColor.FromKnownColor(XKnownColor.Black), 0.5)
        pen_line.DashStyle = XDashStyle.Solid

        Try
            '? ********** <Aus Datenbank lesen> **********
            Using fmcpe1p As New clsDBconnect
                Using fmcpe2p As New clsDBconnect
                    If fmcpe1p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) AndAlso fmcpe2p.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                        query_fmcpe1p = "SELECT *  FROM `" & clsDBconnectLocal.db_table_prost_order_DirectedHours & "` WHERE "
                        query_fmcpe1p = query_fmcpe1p & "`order_id` LIKE ?order_id? AND "
                        query_fmcpe1p = query_fmcpe1p & "`KW` LIKE ?KW? "
                        query_fmcpe1p = query_fmcpe1p & "ORDER BY `employee_name` ASC"
                        query_fmcpe1p = query_fmcpe1p & ";"
                        fmcpe1p.cmd.CommandText = query_fmcpe1p
                        fmcpe1p.cmd.Parameters.Clear()
                        fmcpe1p.cmd.Parameters.AddWithValue("?order_id?", Order.order_id)
                        fmcpe1p.cmd.Parameters.AddWithValue("?KW?", CalWeek)
                        'Debug.Print(clsHelperDB.ParameterQuery(fmcpe1p))
                        Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                            While reader_fmcpe1p.Read()
                                Application.DoEvents()
                                Dim PdfPageDirectedHour As New clsStructures.PdfPageDirectedHoursList
                                Dim DaylyHour As New List(Of clsStructures.PdfDaylyHours)
                                Dim PdfDaylyHour0 As New clsStructures.PdfDaylyHours
                                Dim PdfDaylyHour1 As New clsStructures.PdfDaylyHours
                                Dim PdfDaylyHour2 As New clsStructures.PdfDaylyHours
                                Dim PdfDaylyHour3 As New clsStructures.PdfDaylyHours
                                Dim PdfDaylyHour4 As New clsStructures.PdfDaylyHours
                                Dim PdfDaylyHour5 As New clsStructures.PdfDaylyHours
                                Dim PdfDaylyHour6 As New clsStructures.PdfDaylyHours

                                PdfDaylyHour0.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("monday_v_from"), False, "")
                                PdfDaylyHour0.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("monday_v_to"), False, "")
                                PdfDaylyHour0.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("monday_n_from"), False, "")
                                PdfDaylyHour0.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("monday_n_to"), False, "")
                                PdfDaylyHour0.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("monday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour0)

                                PdfDaylyHour1.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("tuesday_v_from"), False, "")
                                PdfDaylyHour1.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("tuesday_v_to"), False, "")
                                PdfDaylyHour1.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("tuesday_n_from"), False, "")
                                PdfDaylyHour1.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("tuesday_n_to"), False, "")
                                PdfDaylyHour1.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("tuesday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour1)

                                PdfDaylyHour2.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("wednesday_v_from"), False, "")
                                PdfDaylyHour2.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("wednesday_v_to"), False, "")
                                PdfDaylyHour2.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("wednesday_n_from"), False, "")
                                PdfDaylyHour2.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("wednesday_n_to"), False, "")
                                PdfDaylyHour2.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("wednesday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour2)

                                PdfDaylyHour3.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("thursday_v_from"), False, "")
                                PdfDaylyHour3.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("thursday_v_to"), False, "")
                                PdfDaylyHour3.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("thursday_n_from"), False, "")
                                PdfDaylyHour3.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("thursday_n_to"), False, "")
                                PdfDaylyHour3.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("thursday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour3)

                                PdfDaylyHour4.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("friday_v_from"), False, "")
                                PdfDaylyHour4.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("friday_v_to"), False, "")
                                PdfDaylyHour4.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("friday_n_from"), False, "")
                                PdfDaylyHour4.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("friday_n_to"), False, "")
                                PdfDaylyHour4.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("friday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour4)

                                PdfDaylyHour5.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("saturday_v_from"), False, "")
                                PdfDaylyHour5.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("saturday_v_to"), False, "")
                                PdfDaylyHour5.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("saturday_n_from"), False, "")
                                PdfDaylyHour5.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("saturday_n_to"), False, "")
                                PdfDaylyHour5.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("saturday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour5)

                                PdfDaylyHour6.v_from = Helper_Convert.ConvertToString(reader_fmcpe1p("sunday_v_from"), False, "")
                                PdfDaylyHour6.v_to = Helper_Convert.ConvertToString(reader_fmcpe1p("sunday_v_to"), False, "")
                                PdfDaylyHour6.n_from = Helper_Convert.ConvertToString(reader_fmcpe1p("sunday_n_from"), False, "")
                                PdfDaylyHour6.n_to = Helper_Convert.ConvertToString(reader_fmcpe1p("sunday_n_to"), False, "")
                                PdfDaylyHour6.hour = Helper_Convert.ConvertToDouble(reader_fmcpe1p("sunday_hour"), 0)
                                DaylyHour.Add(PdfDaylyHour6)

                                PdfPageDirectedHour.DaylyHour = DaylyHour
                                PdfPageDirectedHour.employee_name = Helper_Convert.ConvertToString(reader_fmcpe1p("employee_name"), False, "")
                                PdfPageDirectedHour.qualification = Helper_Convert.ConvertToString(reader_fmcpe1p("qualification"), False, "")
                                PdfPageDirectedHour.hourly_addition = Helper_Convert.ConvertToDouble(reader_fmcpe1p("hourly_addition"), 0)
                                PdfPageDirectedHour.percent_addition = Helper_Convert.ConvertToDouble(reader_fmcpe1p("percent_addition"), 0)
                                PdfPageDirectedHour.comment = Helper_Convert.ConvertToString(reader_fmcpe1p("comment"), False, "")

                                PdfPageDirectedHourList.Add(PdfPageDirectedHour)
                            End While
                        End Using

                        '!? MaterialListe einlesen
                        PdfMaterialList.Clear()
                        query_fmcpe1p = "SELECT *  FROM `" & clsDBconnectLocal.db_table_prost_order_material & "` WHERE "
                        query_fmcpe1p = query_fmcpe1p & "`order_id` LIKE ?order_id? AND "
                        query_fmcpe1p = query_fmcpe1p & "`KW` LIKE ?KW? "
                        query_fmcpe1p = query_fmcpe1p & "ORDER BY `DateFrom` ASC"
                        query_fmcpe1p = query_fmcpe1p & ";"
                        fmcpe1p.cmd.CommandText = query_fmcpe1p
                        fmcpe1p.cmd.Parameters.Clear()
                        fmcpe1p.cmd.Parameters.AddWithValue("?order_id?", Order.order_id)
                        fmcpe1p.cmd.Parameters.AddWithValue("?KW?", CalWeek)
                        'debug.print(clsHelperDB.ParameterQuery(fmcpe1p))
                        Using reader_fmcpe1p As MySqlDataReader = fmcpe1p.cmd.ExecuteReader
                            While reader_fmcpe1p.Read()
                                Application.DoEvents()
                                Dim PdfMaterial As New clsStructures.PdfPageMaterialList
                                PdfMaterial.sku_extern = Helper_Convert.ConvertToString(reader_fmcpe1p("sku_extern"), False, "")
                                PdfMaterial.DateFrom = Helper_Convert.ConvertToDate(reader_fmcpe1p("DateFrom"), Nothing).ToString("dd.MM.yyyy")
                                PdfMaterial.TimeFrom = Helper_Convert.ConvertToDate(reader_fmcpe1p("DateFrom"), Nothing).ToString("HH:mm")
                                PdfMaterial.DateTo = Helper_Convert.ConvertToDate(reader_fmcpe1p("DateTo"), Nothing).ToString("dd.MM.yyyy")
                                PdfMaterial.TimeTo = Helper_Convert.ConvertToDate(reader_fmcpe1p("DateTo"), Nothing).ToString("HH:mm")
                                PdfMaterial.sel_menge = Helper_Convert.ConvertToDouble(reader_fmcpe1p("sel_menge"), 0)
                                PdfMaterial.sel_material = Helper_Convert.ConvertToString(reader_fmcpe1p("sel_material"), False, "")
                                PdfMaterial.beschreibung1 = Helper_Convert.ConvertToString(reader_fmcpe1p("beschreibung1"), False, "")
                                PdfMaterial.employee_id = Helper_Convert.ConvertToInteger(reader_fmcpe1p("employee_id"), 0)

                                query_fmcpe2p = "SELECT *  FROM `" & clsDBconnectLocal.db_table_prost_personal & "` WHERE "
                                query_fmcpe2p = query_fmcpe2p & "`id` LIKE ?employee_id? "
                                query_fmcpe2p = query_fmcpe2p & ";"
                                fmcpe2p.cmd.CommandText = query_fmcpe2p
                                fmcpe2p.cmd.Parameters.Clear()
                                fmcpe2p.cmd.Parameters.AddWithValue("?employee_id?", PdfMaterial.employee_id)
                                'debug.print(clsHelperDB.ParameterQuery(fmcpe2p))
                                Using reader_fmcpe2p As MySqlDataReader = fmcpe2p.cmd.ExecuteReader
                                    While reader_fmcpe2p.Read()
                                        Application.DoEvents()
                                        PdfMaterial.employee = Helper_Convert.ConvertToString(reader_fmcpe2p("fullname"), False, "")
                                    End While
                                    If IsNothing(PdfMaterial.employee) Then
                                        PdfMaterial.employee = ""
                                    End If
                                End Using
                                PdfMaterialList.Add(PdfMaterial)
                            End While
                        End Using

                    End If
                End Using
            End Using

            '? ********** </Aus Datenbank lesen> **********

            page.Size = PdfSharp.PageSize.A4

            page.Orientation = PageOrientation.Landscape
            Dim gfx As XGraphics = XGraphics.FromPdfPage(page)
            'Dim PdfOptions As XPdfFontOptions = New XPdfFontOptions(PdfFontEncoding.Unicode)
            Dim PdfXFont As XFont = New XFont("Verdana", 20, XFontStyleEx.Bold, PdfOptions)

            pageBorder.page_top = 30
            pageBorder.page_right = page.Width.Point - 30
            pageBorder.page_bottom = page.Height.Point - 30
            pageBorder.page_left = 30

            page_top = pageBorder.page_top
            page_right = pageBorder.page_right
            page_bottom = pageBorder.page_bottom
            page_left = pageBorder.page_left

            '? X-Positionen für Regiestunden festlegen
            Hours_posx.pohx00 = pageBorder.page_left
            Hours_posx.pohx01 = Hours_posx.pohx00 + 12
            Hours_posx.pohx02 = Hours_posx.pohx01 + 100
            Hours_posx.pohx03 = Hours_posx.pohx02 + 22
            Dim PdfXPosWeekList As New List(Of clsStructures.PdfXPosWeek)
            Dim po_end As Double = 0
            Dim po As Double = Hours_posx.pohx03 - 60
            For i As Integer = 0 To 6
                po = po + 60
                Dim PdfXPosWeek As New clsStructures.PdfXPosWeek
                PdfXPosWeek.day_id = i
                PdfXPosWeek.weekday = Weekdays(i)
                PdfXPosWeek.pos_0 = po
                PdfXPosWeek.pos_1 = po + 20
                PdfXPosWeek.pos_2 = po + 40
                PdfXPosWeek.pos_3 = po + 60
                PdfXPosWeekList.Add(PdfXPosWeek)
                po_end = PdfXPosWeek.pos_3
            Next
            Hours_posx.pohx04 = po_end
            Hours_posx.pohx05 = Hours_posx.pohx04 + 30
            Hours_posx.pohx06 = Hours_posx.pohx05 + 25
            Hours_posx.pohx07 = Hours_posx.pohx06 + 25
            Hours_posx.pohx08 = pageBorder.page_right

            '? X-Positionen für Material/Fußzeile festlegen
            Footer_posx.pomx00 = pageBorder.page_left
            Footer_posx.pomx01 = Hours_posx.pohx02
            Footer_posx.pomx02 = PdfXPosWeekList(0).pos_1
            Footer_posx.pomx03 = PdfXPosWeekList(1).pos_0
            Footer_posx.pomx04 = PdfXPosWeekList(1).pos_2
            Footer_posx.pomx05 = PdfXPosWeekList(2).pos_1
            Footer_posx.pomx06 = PdfXPosWeekList(3).pos_0
            Footer_posx.pomx07 = PdfXPosWeekList(3).pos_2
            Footer_posx.pomx08 = PdfXPosWeekList(4).pos_2
            Footer_posx.pomx09 = pageBorder.page_right

            '!? Gesamthöhe berechnen
            Dim gesh As Double = 0
            Dim gesh1 As Double = 0
            gesh += 100                                   ' Kopfzeilen
            gesh += 16                                    ' Regiestunden - Kopfzeilen 
            gesh += PdfPageDirectedHourList.Count * 20  ' Regiestunden
            gesh += 33                                    ' Regiestunden Fußzeile
            gesh += 10                                    ' Materialzeilen - Kopfzeilen
            gesh += PdfMaterialList.Count * 15          ' Materialzeilen
            gesh += SignatureFieldHeight + 15          ' Fusszeile mit Unterschriftenfeldern
            'Debug.Print("Gesamthöhe: " & gesh.ToString("0.00"))

            '!? Koordinaten drucken
            'If Helper.IsIDE Then
            '    Call HelperLocal.Print_CoordinateGrid(gfx, pen_line, page)
            'End If


            'If gesh < pageBorder.page_bottom Then
            Dim deltaH1 As Double = Math.Floor(((pageBorder.page_bottom - gesh) / 2) / 20)
            Dim deltaH2 As Double = Math.Floor(((pageBorder.page_bottom - gesh) / 2) / 15)

            '! #################### Regiestunden ####################

            '!? Kopfzeilen      Höhe: 100
            Dim Logo As Image
            Using FormChangePassword As New frmChangePassword
                Logo = FormChangePassword.CompanyInfo.CompanyLogo
            End Using
            posy = HelperLocal.Print_HeaderLines(gfx, PdfOptions, pen_line, pageBorder, PageNumber, Order, WeekStart, WeekEnd, CalWeek, Logo)

            '!? Regiestunden - Kopfzeilen      Höhe: 16
            posy = HelperLocal.Print_DirectedHoursHeadline(gfx, PdfOptions, posy, pen_line, pageBorder, Hours_posx, PdfXPosWeekList)

            '!? Regiestunden      Höhe: 20
            Dim counter As Integer = 0
            Dim WeekTotalHours As Double = 0
            For Each PdfPageDirectedHour As clsStructures.PdfPageDirectedHoursList In PdfPageDirectedHourList
                Application.DoEvents()
                counter += 1
                Dim RetVal As New clsStructures.PdfDirectedHoursReturn
                RetVal = HelperLocal.Print_DirectedHourLine(gfx, PdfOptions, posy, Footer_posx, pen_line, pageBorder, Hours_posx, PdfXPosWeekList, PdfPageDirectedHour, counter, WeekTotalHours)
                WeekTotalHours = RetVal.WeekTotalHours
                posy = RetVal.posy

                If posy > pageBorder.page_bottom - SignatureFieldHeight - 10 Then
                    '!? Fusszeile ohne Unterschriftenfeldern      Höhe: SignatureFieldHeight
                    posy = pageBorder.page_bottom - SignatureFieldHeight
                    posy = HelperLocal.Print_FootLineNextPage(gfx, PdfOptions, posy, Footer_posx, pen_line, SignatureFieldHeight, pageBorder, PageNumber)

                    '!? Seite hinzufügen und Positionen zurücksetzen+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
                    PageNumber += 1
                    posy = 0
                    Dim NewPage As PdfPage = document.AddPage
                    NewPage.Size = PdfSharp.PageSize.A4
                    NewPage.Orientation = PageOrientation.Landscape

                    gfx = XGraphics.FromPdfPage(NewPage)

                    '!? Kopfzeilen      Höhe: 100
                    posy = HelperLocal.Print_HeaderLines(gfx, PdfOptions, pen_line, pageBorder, PageNumber, Order, WeekStart, WeekEnd, CalWeek, Logo)

                    '!? Regiestunden - Kopfzeilen      Höhe: 16
                    posy = HelperLocal.Print_DirectedHoursHeadline(gfx, PdfOptions, posy, pen_line, pageBorder, Hours_posx, PdfXPosWeekList)

                End If
            Next
            For i As Double = 1 To deltaH1
                Application.DoEvents()
                counter += 1
                Dim RetVal As New clsStructures.PdfDirectedHoursReturn
                Dim PdfPageDirectedHour As New clsStructures.PdfPageDirectedHoursList
                RetVal = HelperLocal.Print_DirectedHourLine(gfx, PdfOptions, posy, Footer_posx, pen_line, pageBorder, Hours_posx, PdfXPosWeekList, PdfPageDirectedHour, counter, WeekTotalHours)
                WeekTotalHours = RetVal.WeekTotalHours
                posy = RetVal.posy

            Next

            '!? Regiestunden Fußzeile      Höhe: 13
            posy = HelperLocal.Print_DirectedHourFootLine(gfx, PdfOptions, posy, Footer_posx, pen_line, pageBorder, Hours_posx, PdfXPosWeekList, WeekTotalHours, Order.work_description)

            '! #################### Materialzeilen ####################

            '!? Materialzeilen - Kopfzeilen      Höhe: 10
            posy = HelperLocal.Print_MaterialHeaderLine(gfx, PdfOptions, posy, Footer_posx, pen_line)

            '!? Materialzeilen      Höhe: 15
            For Each PdfMaterial As clsStructures.PdfPageMaterialList In PdfMaterialList
                posy = HelperLocal.Print_MaterialLine(gfx, PdfOptions, posy, Footer_posx, pen_line, PdfMaterial)

                If posy > pageBorder.page_bottom - SignatureFieldHeight - 20 Then
                    '!? Fusszeile ohne Unterschriftenfeldern      Höhe: SignatureFieldHeight
                    posy = pageBorder.page_bottom - SignatureFieldHeight
                    posy = HelperLocal.Print_FootLineNextPage(gfx, PdfOptions, posy, Footer_posx, pen_line, SignatureFieldHeight, pageBorder, PageNumber)

                    '!? Seite hinzufügen und Positionen zurücksetzen+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
                    PageNumber += 1
                    posy = 0
                    Dim NewPage As PdfPage = document.AddPage
                    NewPage.Size = PdfSharp.PageSize.A4
                    NewPage.Orientation = PageOrientation.Landscape
                    gfx = XGraphics.FromPdfPage(NewPage)

                    '!? Kopfzeilen      Höhe: 100
                    posy = HelperLocal.Print_HeaderLines(gfx, PdfOptions, pen_line, pageBorder, PageNumber, Order, WeekStart, WeekEnd, CalWeek, Logo)

                    '!? Materialzeilen - Kopfzeilen      Höhe: 10
                    posy = HelperLocal.Print_MaterialHeaderLine(gfx, PdfOptions, posy, Footer_posx, pen_line)

                End If

            Next
            For i As Double = 1 To deltaH2
                Dim PdfMaterial As New clsStructures.PdfPageMaterialList
                posy = HelperLocal.Print_MaterialLine(gfx, PdfOptions, posy, Footer_posx, pen_line, PdfMaterial)
            Next

            '!? Fusszeile mit Unterschriftenfeldern      Höhe: SignatureFieldHeight
            posy = pageBorder.page_bottom - SignatureFieldHeight
            posy = HelperLocal.Print_FootLine(gfx, PdfOptions, posy, Footer_posx, pen_line, SignatureFieldHeight, pageBorder)
            'End If

            gfx.Dispose()
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return page
    End Function
    Public Shared Function GetPdfExportFilenames(ByVal Order As clsLoadLists.OrderData,
                                                 ByVal StartWeek As String,
                                                 ByVal EndWeek As String
                                                 ) As clsStructures.PdfPaths
        Dim ReturnPaths As New clsStructures.PdfPaths
        Dim TempFileName As String = ""
        Dim TempFileNameSigned As String = ""
        Dim TempPath As String = HelperLocal.GetTempPath

        Try
            Do
                Application.DoEvents()
                TempFileName = TempPath & Helper.MD5StringHash("ProStruktura_PDF_Auftrag_" & Now.ToString) & ".pdf"
                TempFileNameSigned = TempFileName.Replace(".pdf", "_signed.pdf")

                If Not File.Exists(TempFileName) AndAlso Not File.Exists(TempFileNameSigned) Then
                    Exit Do
                End If
                Helper.wait(500)
            Loop

            Dim PathSave As String = Helper.ValPath(Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "Path_PDF_Export"), False, ""), True)
            Dim CreatePathOrder As Boolean = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Parameter", "CreatePathOrder"), False)
            If CreatePathOrder Then
                PathSave = Helper.ValPath(Helper.ValPath(PathSave, True) & Order.order_id.ToString & "\", True)
            Else
                PathSave = Helper.ValPath(Helper.ValPath(PathSave, True) & Format(Now, "yyyy") & "\" & Format(Now, "MM") & "\" & Format(Now, "dd") & "\", True)
            End If
            Dim EndW As String = ""
            Dim CWeek1 As String = ""
            Dim CYear1 As String = ""
            Dim reg1 As Regex = New Regex("(\d\d\d\d)(-W)(\d+)", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
            Dim res1 As Match = reg1.Match(StartWeek)
            If (res1.Success) Then
                CYear1 = res1.Groups(1).ToString
                CWeek1 = res1.Groups(3).ToString
            End If
            Dim StartW As String = CYear1.ToString & "KW" & CWeek1
            If Not StartWeek.Equals(EndWeek, StringComparison.CurrentCultureIgnoreCase) Then
                Dim CWeek2 As String = ""
                Dim CYear2 As String = ""
                Dim reg2 As Regex = New Regex("(\d\d\d\d)(-W)(\d+)", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
                Dim res2 As Match = reg2.Match(EndWeek)
                If (res2.Success) Then
                    CYear2 = res2.Groups(1).ToString
                    CWeek2 = res2.Groups(3).ToString
                End If
                EndW = "-" & CYear2.ToString & "KW" & CWeek2
            End If
            Dim SignedPDFfilename As String = PathSave & Now.ToString("yyyy-MM-dd") & " - " & Order.best_nr & " - " & Order.office_id.ToString("0000") & " - Regie" & StartW & EndW & " - " & Order.order_id & ".pdf"
            'Dim SignedPDFfilename As String = PathSave & Order.order_date.ToString("yyyy-MM-dd") & " - " & Order.best_nr & " - " & Order.office_id.ToString("0000") & " - RegieKW" & CWeek & ".pdf"

            ReturnPaths.TempPath = TempPath
            ReturnPaths.TempFile = TempFileName
            ReturnPaths.TempSignedPath = TempPath
            ReturnPaths.TempSignedFile = TempFileNameSigned
            ReturnPaths.PdfPath = PathSave
            ReturnPaths.PdfFile = SignedPDFfilename

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return ReturnPaths
    End Function
    'Public Shared Sub SaveMailPdfExport(ByVal PdfExportPaths As PdfPaths,
    '                                    ByVal Order As OrderData,
    '                                    ByVal Customer As TimeShare_SearchOrders.SearchOrders1.CustomerData,
    '                                    ByVal SignatureFieldHeight As Integer
    '                                    )

    '    Try
    '        If File.Exists(PdfExportPaths.TempFile) Then
    '            Dim DigitalSignatureFile As String = ""
    '            Dim DoSignPdf As Boolean = False
    '            DigitalSignatureFile = frmMDI_Main.LoggedOnUser.SignatureFile
    '            DoSignPdf = frmMDI_Main.LoggedOnUser.isSignatureActive
    '            If DoSignPdf AndAlso File.Exists(DigitalSignatureFile) Then
    '                Dim SetPdfSignature As New clsstructures.SetPdfSignatureDef
    '                SetPdfSignature.Reason = "Auftrag"
    '                SetPdfSignature.Location = frmMDI_Main.CompanyInfo.city
    '                SetPdfSignature.Rectangle_X = 130
    '                SetPdfSignature.Rectangle_Y = 30
    '                SetPdfSignature.Rectangle_W = 100
    '                SetPdfSignature.Rectangle_H = SignatureFieldHeight

    '                PdfExportPaths.TempFile1 = HelperLocal.SignWithThisCert(PdfExportPaths.TempFile, PdfExportPaths.TempSignedFile, DigitalSignatureFile, SetPdfSignature)
    '                If Not String.IsNullOrEmpty(PdfExportPaths.TempFile1) Then
    '                    PdfExportPaths.TempFile = PdfExportPaths.TempFile1
    '                End If
    '            End If
    '            If PdfExportPaths.PdfFile <> "" AndAlso File.Exists(PdfExportPaths.PdfFile) Then
    '                Try
    '                    File.Delete(PdfExportPaths.PdfFile)
    '                Catch ex As Exception
    '                    MessageBoxEx.Show(Me,"Es ist bereits ein signiertes PDF mit dem Namen " & Environment.NewLine & Environment.NewLine & PdfExportPaths.PdfFile & Environment.NewLine & Environment.NewLine & " vorhanden.", "PDF-Erstellung", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                    Exit Sub
    '                End Try
    '            Else

    '            End If
    '            If Not IsNothing(PdfExportPaths.TempFile1) Then
    '                If PdfExportPaths.TempFile1 <> "" Then
    '                    PdfExportPaths.TempFile = PdfExportPaths.TempFile1
    '                Else
    '                    MessageBoxEx.Show(Me,"Sie haben die Erstellung der digitalen Signatur abgebrochen." & Environment.NewLine & "" & Environment.NewLine & "Das PDF wird jetzt ohne digitale Signatur erstellt.", "Signatur fehlgeschlagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    '                End If
    '            End If
    '            File.Copy(PdfExportPaths.TempFile, PdfExportPaths.PdfFile, True)

    '            If PdfExportPaths.TempFile <> "" AndAlso File.Exists(PdfExportPaths.TempFile) Then
    '                Dim pdfDocument = PdfiumViewer.PdfDocument.Load(PdfExportPaths.TempFile)
    '                frmMDI_Main.PdfViewer1.Tag = pdfDocument
    '                frmMDI_Main.PdfViewer1.Renderer.Load(pdfDocument)
    '                frmMDI_Main.Btn_ShowPdfInNewForm.Tag = PdfExportPaths.TempFile
    '                frmMDI_Main.Btn_OpenPdfExplorerPath.Tag = PdfExportPaths.PdfPath
    '                frmMDI_Main.Btn_ShowPdfInNewForm.Enabled = True
    '                frmMDI_Main.Btn_OpenPdfExplorerPath.Enabled = True
    '                frmMDI_Main.Btn_PrintPdf.Enabled = True
    '                frmMDI_Main.Btn_SendPdfAsEmail.Enabled = Helper_Convert.ConvertToBoolean(helper.SelectReadSettingsFrom( MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\email", "EnableEmail"), False) 
    '                frmMDI_Main.Btn_PdfFitBest.Enabled = True
    '                frmMDI_Main.Btn_PdfFitHeight.Enabled = True
    '                frmMDI_Main.Btn_PdfFitWidth.Enabled = True
    '            End If
    '            Dim MailOrder As New frmSalesConfirmation.MailOrderPdf
    '            MailOrder.Filename = PdfExportPaths.PdfFile
    '            MailOrder.order_id = Order.order_id
    '            MailOrder.BestNr = Order.best_nr & "." & Order.best_nr1
    '            MailOrder.DefaultMailAddressFrom = Customer.mail_orderaddress
    '            MailOrder.DefaultMailAddressName = Customer.mail_ordername
    '            frmMDI_Main.Btn_SendPdfAsEmail.Tag = MailOrder
    '        Else

    '        End If

    '    Catch ex As Exception
    '        call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
    '        If Helper.IsIDE() Then
    '            Stop
    '        End If
    '    End Try
    'End Sub
    Public Shared Function DoDbTestRegular() As Boolean

        Dim TestResult As New Helper_CheckConnect.DBTestResult
        Dim DBCheckOk As Boolean = False
        Try
            For i As Integer = 0 To 5
                Try
                    Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_User"), False, ""))
                    clsDBconnectLocal.user_prost = Helper_cCrypt.DecryptedString
                    Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Password"), False, ""))
                    clsDBconnectLocal.pass_prost = Helper_cCrypt.DecryptedString
                    Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Host"), False, ""))
                    clsDBconnectLocal.host_prost = Helper_cCrypt.DecryptedString
                    Helper_cCrypt.Decrypt(256, Helper_Convert.ConvertToString(helper.SelectReadSettingsFrom(MainProgram.clsMain.RegistryHiveValue, MainProgram.clsMain.RegistryPath & "\Database\" & clsDBconnectLocal.DBRegFolder_ProStruktura, "db_Databasename"), False, ""))
                    clsDBconnectLocal.db_prost = Helper_cCrypt.DecryptedString
                    TestResult = Helper_CheckConnect.TestDbConnection(clsDBconnectLocal.user_prost, clsDBconnectLocal.pass_prost, clsDBconnectLocal.host_prost, clsDBconnectLocal.db_prost)
                    If TestResult.Result Then
                        'Anbindung OK!
                        DBCheckOk = True
                        'Exit For
                        Return DBCheckOk
                    Else
                        'Anbindung fehlerhaft!
                        Call ErrorHandling.HandleErrorCatch("Datenbankanbindung ist fehlgeschlagen.", Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "Info: " & TestResult.Message)
                        DBCheckOk = False
                    End If
                Catch ex As MySqlException
                    Debug.Write(ex)
                    If Helper.IsIDE() Then Stop
                End Try
                Helper.wait(500)
            Next
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return DBCheckOk
    End Function
    Public Shared Sub HtmlEditorText(ByVal WebEditor As Editor, Optional ByVal BodyHtml As String = "", Optional ByVal BodyText As String = "")
        If String.IsNullOrWhiteSpace(BodyHtml) AndAlso String.IsNullOrWhiteSpace(BodyText) Then
            HelperLocal.Invoke_WebEditor_TextHtml(WebEditor, "")
        ElseIf Not String.IsNullOrWhiteSpace(BodyHtml) AndAlso String.IsNullOrWhiteSpace(BodyText) Then
            HelperLocal.Invoke_WebEditor_TextHtml(WebEditor, BodyHtml)
        ElseIf String.IsNullOrWhiteSpace(BodyHtml) AndAlso Not String.IsNullOrWhiteSpace(BodyText) Then
            HelperLocal.Invoke_WebEditor_TextText(WebEditor, BodyText)
        Else
            HelperLocal.Invoke_WebEditor_TextHtml(WebEditor, BodyHtml)
        End If

    End Sub
    Public Shared Sub CloseForms(ByVal frmMe As Form)
        Try
            Using FormMain As New frmMain
                For Each child As Form In frmMe.MdiChildren
                    If child.Name <> frmMe.Name Then
                        child.Close()
                        child.Dispose()
                    End If
                Next
                frmMe.Close()
                Using FormMDI_Start As New frmMDI_Start
                    FormMDI_Start.MdiParent = FormMain
                    FormMDI_Start.Show()
                    FormMDI_Start.WindowState = FormWindowState.Maximized
                End Using
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Public Shared Sub CloseAllMdiForms()
        Using FormMain As New frmMain
            For Each child As Form In FormMain.MdiChildren
                child.Close()
            Next
            Dim dlg_frmMDI_Start As New frmMDI_Start()
            dlg_frmMDI_Start.MdiParent = FormMain
            dlg_frmMDI_Start.Show()
            dlg_frmMDI_Start.WindowState = FormWindowState.Maximized
        End Using

    End Sub
    Public Shared Sub WriteHistory(order_id As Integer, action As String, Optional info1 As String = "", Optional info2 As String = "", Optional info3 As String = "", Optional info4 As String = "", Optional WriteLog As Boolean = False)
        Dim result As Boolean = False
        Dim query_history As String = ""

        Try
            If WriteLog Then
                Call Helper_Logger.writelog(Level.Info, "InvoiceNumber: " & order_id & " ==> " & action & Environment.NewLine &
                                                                    info1 & Environment.NewLine &
                                                                    info2 & Environment.NewLine &
                                                                    info3 & Environment.NewLine &
                                                                    info4)
            End If

            Using db_mmwh1c As New clsDBconnect
                If db_mmwh1c.connect(clsDBconnectLocal.SelectDatabase.Prostruktura) Then
                    query_history = "INSERT INTO `" & clsDBconnectLocal.db_table_prost_history & "` "
                    query_history = query_history & "(`id`, `datum`, `order_id`, `aktion`, `host`, `user`, `info1`, `info2`, `info3`, `info4`)"
                    query_history = query_history & " VALUES ("
                    query_history = query_history & "null, "
                    query_history = query_history & "?DatNow?, "
                    query_history = query_history & "?order_id?, "
                    query_history = query_history & "?action?, "
                    query_history = query_history & "?host?, "
                    query_history = query_history & "?user?, "
                    query_history = query_history & "?info1?, "
                    query_history = query_history & "?info2?, "
                    query_history = query_history & "?info3?, "
                    query_history = query_history & "?info4? "
                    query_history = query_history & ");"
                    db_mmwh1c.cmd.CommandText = query_history
                    db_mmwh1c.cmd.Parameters.Clear()
                    db_mmwh1c.cmd.Parameters.AddWithValue("?DatNow?", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                    db_mmwh1c.cmd.Parameters.AddWithValue("?order_id?", order_id)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?action?", action)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?host?", MainProgram.clsMain.MachineName)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?user?", MainProgram.clsMain.LoggedOnUser.fullname)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?info1?", info1)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?info2?", info2)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?info3?", info3)
                    db_mmwh1c.cmd.Parameters.AddWithValue("?info4?", info4)
                    'Debug.Print(clsHelperDB.ParameterQuery(db_mmwh1c))
                    db_mmwh1c.cmd.ExecuteNonQuery()
                End If
            End Using

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False, "")
            If Helper.IsIDE() Then Stop
        End Try
    End Sub
    Public Shared Sub WriteInfoSplitter(ByVal Text As String, ByVal Optional TimeOut As Integer = 0)
        Using FormMain As New frmMain
            If FormMain.IsHandleCreated Then
                Call frmMain.WriteInfo(FormMain.Lbl_Info, "Programm wird geschlossen - Hintergrundthreads werden beendet.", TimeOut)
            End If
        End Using
    End Sub

    Public Shared Sub popupNotifier(ByVal strTitle As String,
                                    ByVal strContent As String,
                                    ByVal Optional nTimeToShow As Integer = 500,
                                    ByVal Optional nTimeToStay As Integer = 50000,
                                    ByVal Optional nTimeToHide As Integer = 500,
                                    ByVal Optional notify As Integer = 1,
                                    ByVal Optional imageshow As Image = Nothing)
        If IsNothing(imageshow) Then
            imageshow = My.Resources.info
        End If
        Using FormMain As New frmMain
            FormMain.popupNotifier1.popup(strTitle, strContent, nTimeToShow, nTimeToStay, nTimeToHide, notify, imageshow)

        End Using


    End Sub

    Friend Shared Function FormIsLoaded(ByVal sName As String) As Boolean
        Dim bResult As Boolean = False

        ' alle geöffneten Forms durchlauden
        For Each oForm As Form In Application.OpenForms
            If oForm.Name.Equals(sName, StringComparison.CurrentCultureIgnoreCase) Then
                bResult = True
                Return bResult
                'Exit For
            End If
        Next

        Return bResult
    End Function

#Region "WebEditor"
    ' ---------- Invoke_WebEditor_TextHtml --------------------------------------------------
    Public Shared Sub Invoke_WebEditor_TextHtml(ByVal Target As Editor, ByVal TextHtml As String, Optional ByVal Tag As Object = Nothing)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.BodyHtml = TextHtml
                              If Not IsNothing(Tag) Then
                                  Target.Tag = Tag
                              End If
                          End Sub)
        Else
            Target.BodyHtml = TextHtml
            If Not IsNothing(Tag) Then
                Target.Tag = Tag
            End If
        End If
    End Sub
    ' ---------- Invoke_WebEditor_TextText --------------------------------------------------
    Public Shared Sub Invoke_WebEditor_TextText(ByVal Target As Editor, ByVal TextText As String, Optional ByVal Tag As Object = Nothing)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.BodyText = TextText
                              If Not IsNothing(Tag) Then
                                  Target.Tag = Tag
                              End If
                          End Sub)
        Else
            Target.BodyText = TextText
            If Not IsNothing(Tag) Then
                Target.Tag = Tag
            End If
        End If
    End Sub
    ' ---------- Invoke_WebEditor_Tag --------------------------------------------------
    Public Shared Sub Invoke_WebEditor_Tag(ByVal Target As Editor, ByVal Tag As Object)
        If Target.InvokeRequired Then
            Target.Invoke(Sub()
                              Target.Tag = Tag
                          End Sub)
        Else
            Target.Tag = Tag
        End If
    End Sub

#End Region

#Region "Berechtigungen"
    Friend Enum FileAccessRights
        RW_access = 0
        R_access = 1
        W_access = 2
        Special_Access = 3
    End Enum
    Friend Structure ResultFileAccessRights
        Friend AccessRightsShort As FileAccessRights
        Friend AccessRightsLong As String
        Friend Sub New(ByVal Optional _AccessRightsShort As FileAccessRights = Nothing,
                       ByVal Optional _AccessRightsLong As String = ""
                       )
            AccessRightsShort = _AccessRightsShort
            AccessRightsLong = _AccessRightsLong
        End Sub
    End Structure
    Friend Structure ResultRegistryAccessRights
        Friend AccessRule As RegistryAccessRule
        Friend User As String
        Friend Type As AccessControlType
        Friend Rights As RegistryRights
        Friend Inheritance As InheritanceFlags
        Friend Propagation As PropagationFlags
        Friend Inherited As Boolean
        Friend Sub New(ByVal Optional _AccessRule As RegistryAccessRule = Nothing,
                       ByVal Optional _User As String = "",
                       ByVal Optional _Type As AccessControlType = Nothing,
                       ByVal Optional _Rights As RegistryRights = Nothing,
                       ByVal Optional _Inheritance As InheritanceFlags = Nothing,
                       ByVal Optional _Propagation As PropagationFlags = Nothing,
                       ByVal Optional _Inherited As Boolean = False)
            AccessRule = _AccessRule
            User = _User
            Type = _Type
            Rights = _Rights
            Inheritance = _Inheritance
            Propagation = _Propagation
            Inherited = _Inherited
        End Sub
    End Structure

    Friend Shared Function CheckRegistryAccessRights(ByVal StrRegKey As String, ByVal WriteLog As Boolean) As ResultRegistryAccessRights
        Dim regKey As RegistryKey = Nothing
        Dim CurrentUser As WindowsIdentity = WindowsIdentity.GetCurrent()
        Dim ResultValue As New ResultRegistryAccessRights

        Try
            If WriteLog Then Call Helper_Logger.writelog(Level.Info, "Es werden die Zugriffsberechtigungen für den Registry-Path " & StrRegKey & " geprüft")
            Select Case MainProgram.clsMain.RegistryHiveValue
                Case RegistryHive.ClassesRoot
                    regKey = Registry.ClassesRoot.OpenSubKey(StrRegKey, True)
                Case RegistryHive.CurrentConfig
                    regKey = Registry.CurrentConfig.OpenSubKey(StrRegKey, True)
                Case RegistryHive.CurrentUser
                    regKey = Registry.CurrentUser.OpenSubKey(StrRegKey, True)
                Case RegistryHive.LocalMachine
                    regKey = Registry.LocalMachine.OpenSubKey(StrRegKey, True)
                Case RegistryHive.PerformanceData
                    regKey = Registry.PerformanceData.OpenSubKey(StrRegKey, True)
                Case RegistryHive.Users
                    regKey = Registry.Users.OpenSubKey(StrRegKey, True)
            End Select

            Dim security As RegistrySecurity = regKey.GetAccessControl()
            Dim RegAccessResult As String = ""
            'For Each ar As RegistryAccessRule In security.GetAccessRules(True, True, GetType(System.Security.Principal.NTAccount))
            For Each ar As RegistryAccessRule In security.GetAccessRules(True, True, GetType(SecurityIdentifier))
                Dim account As String = ""
                Try
                    account = New SecurityIdentifier(ar.IdentityReference.Value).Translate(GetType(NTAccount)).ToString()
                Catch ex As IdentityNotMappedException
                    Debug.Write(ar.IdentityReference.Value & Environment.NewLine & ex.Message)
                    'If Helper.IsIDE() Then Stop
                End Try
                If CurrentUser.Owner.ToString = ar.IdentityReference.Value Then
                    ResultValue.AccessRule = ar
                    Console.WriteLine("        User: {0}", ar.IdentityReference.Value & " (" & account & ")")
                    Console.WriteLine("        Type: {0}", ar.AccessControlType)
                    Console.WriteLine("      Rights: {0}", ar.RegistryRights)
                    Console.WriteLine(" Inheritance: {0}", ar.InheritanceFlags)
                    Console.WriteLine(" Propagation: {0}", ar.PropagationFlags)
                    Console.WriteLine("   Inherited: {0}", ar.IsInherited)
                    Console.WriteLine()
                    ResultValue.User = ar.IdentityReference.Value & " (" & account & ")"
                    ResultValue.Type = ar.AccessControlType
                    ResultValue.Rights = ar.RegistryRights
                    ResultValue.Inheritance = ar.InheritanceFlags
                    ResultValue.Propagation = ar.PropagationFlags
                    ResultValue.Inherited = ar.IsInherited
                    RegAccessResult = ""
                    RegAccessResult = RegAccessResult & "        User: " & ar.IdentityReference.Value & " (" & account & ") (Current User)" & Environment.NewLine
                    RegAccessResult = RegAccessResult & "        Type: " & ar.AccessControlType & Environment.NewLine
                    RegAccessResult = RegAccessResult & "      Rights: " & ar.RegistryRights & Environment.NewLine
                    RegAccessResult = RegAccessResult & " Inheritance: " & ar.InheritanceFlags & Environment.NewLine
                    RegAccessResult = RegAccessResult & " Propagation: " & ar.PropagationFlags & Environment.NewLine
                    RegAccessResult = RegAccessResult & "   Inherited: " & ar.IsInherited & Environment.NewLine
                    RegAccessResult = RegAccessResult & "===========================================" & Environment.NewLine
                    If WriteLog Then Call Helper_Logger.writelog(Level.Info, "Es wurden für den Registry-Path " & StrRegKey & " folgende Zugriffsberechtigungen ermittelt: " &
                                                                         Environment.NewLine &
                                                                         RegAccessResult & "FullControl: " & ar.RegistryRights.HasFlag(RegistryRights.FullControl).ToString & Environment.NewLine &
                                                                         "CreateSubKey: " & ar.RegistryRights.HasFlag(RegistryRights.CreateSubKey).ToString & Environment.NewLine &
                                                                         "Delete: " & ar.RegistryRights.HasFlag(RegistryRights.Delete).ToString & Environment.NewLine &
                                                                         "EnumerateSubKeys: " & ar.RegistryRights.HasFlag(RegistryRights.EnumerateSubKeys).ToString & Environment.NewLine &
                                                                         "QueryValues: " & ar.RegistryRights.HasFlag(RegistryRights.QueryValues).ToString & Environment.NewLine &
                                                                         "ReadKey: " & ar.RegistryRights.HasFlag(RegistryRights.ReadKey).ToString & Environment.NewLine
                                                             )
                    Return ResultValue
                Else
                    RegAccessResult = RegAccessResult & "        User: " & ar.IdentityReference.Value & " (" & account & ")" & Environment.NewLine
                    RegAccessResult = RegAccessResult & "        Type: " & ar.AccessControlType & Environment.NewLine
                    RegAccessResult = RegAccessResult & "      Rights: " & ar.RegistryRights & Environment.NewLine
                    RegAccessResult = RegAccessResult & " Inheritance: " & ar.InheritanceFlags & Environment.NewLine
                    RegAccessResult = RegAccessResult & " Propagation: " & ar.PropagationFlags & Environment.NewLine
                    RegAccessResult = RegAccessResult & "   Inherited: " & ar.IsInherited & Environment.NewLine
                    RegAccessResult = RegAccessResult & "===========================================" & Environment.NewLine
                End If
            Next
            If WriteLog Then Call Helper_Logger.writelog(Level.Info, "Es wurden für den Registry-Path " &
                                                                 StrRegKey &
                                                                 " folgende Zugriffsberechtigungen ermittelt: " & Environment.NewLine &
                                                                 RegAccessResult)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return ResultValue
    End Function
    Friend Shared Function CheckFileAccessRights(ByVal WriteLog As Boolean, ByVal Optional Filepath As String = "") As ResultFileAccessRights
        Dim CheckResult As FileAccessRights
        Dim ReturnCheckResult As New ResultFileAccessRights

        Try
            If WriteLog Then Call Helper_Logger.writelog(Level.Info, "Es werden die Dateizugriffsberechtigungen für " & Filepath & " geprüft")
            If String.IsNullOrWhiteSpace(Filepath) OrElse File.Exists(Filepath) Then
                Filepath = Application.ExecutablePath
            End If
            Dim rights As clsCheckUserFileAccessRights = New clsCheckUserFileAccessRights(Filepath)
            If rights.canWrite() AndAlso rights.canRead() Then
                CheckResult = FileAccessRights.RW_access
            Else
                If rights.canWrite() Then
                    CheckResult = FileAccessRights.W_access
                ElseIf rights.canRead() Then
                    CheckResult = FileAccessRights.R_access
                Else
                    CheckResult = FileAccessRights.Special_Access
                End If
            End If
            ReturnCheckResult.AccessRightsShort = CheckResult
            Dim RightString As String = rights.ToString.Replace(",", Environment.NewLine)
            ReturnCheckResult.AccessRightsLong = RightString
            If WriteLog Then Call Helper_Logger.writelog(Level.Info, "Es wurden für " & Filepath & " folgende Dateizugriffsberechtigungen ermittelt: " & CheckResult & Environment.NewLine & Environment.NewLine & "Explicite Fileberechtigungen: " & Environment.NewLine & "==============================" & Environment.NewLine & RightString)

        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return ReturnCheckResult
    End Function
#End Region
#Region "Settings"
    Friend Shared Function ReadSettingsFromDB(ByVal SourceProgram As ReadWriteSettingFor,
                                              ByVal Key As String,
                                              ByVal Key_1 As String,
                                              ByVal Database As clsDBconnectLocal.SelectDatabase,
                                              ByVal DbTable As String,
                                              Optional ByVal ProgramOther As String = ""
                                              ) As ReadSettingReturn
        Dim Result As ReadSettingReturn = Nothing
        Dim Program As String = ""
        Select Case SourceProgram
            Case ReadWriteSettingFor.all
                Program = "all"
            Case ReadWriteSettingFor.Server
                Program = "Server"
            Case ReadWriteSettingFor.MailServer
                Program = "MailServer"
            Case ReadWriteSettingFor.Client
                Program = "Client"
            Case ReadWriteSettingFor.Other
                Program = ProgramOther
        End Select
        If Helper_Convert.ConvertToString(DbTable, False, "") <> "" Then
            Dim query As String = ""
            Dim Value As String = ""
            Dim Value_1 As String = ""
            Using db_rsfdb As New clsDBconnect
                If db_rsfdb.connect(Database) Then
                    query = "SELECT * FROM `" & DbTable & "` WHERE"
                    query = query & " `Programm` = ?Programm? AND "
                    query = query & " `Key` = ?Key? AND "
                    query = query & " `Key_1` = ?Key_1?"
                    query = query & ";"
                    db_rsfdb.cmd.CommandText = query
                    db_rsfdb.cmd.Parameters.Clear()
                    db_rsfdb.cmd.Parameters.AddWithValue("?Programm?", Program)
                    db_rsfdb.cmd.Parameters.AddWithValue("?Key?", Key)
                    db_rsfdb.cmd.Parameters.AddWithValue("?Key_1?", Key_1)
                    'Debug.Print(ParameterQuery(db_rsfdb))
                    Dim Value_Old As String = ""
                    Using reader_1t As MySqlDataReader = db_rsfdb.cmd.ExecuteReader
                        While reader_1t.Read()
                            Application.DoEvents()
                            Result.Value = Helper_Convert.ConvertToString(reader_1t.Item("Value"), False, "")
                            Result.Value_1 = Helper_Convert.ConvertToString(reader_1t.Item("Value_1"), False, "")
                        End While
                    End Using
                End If
            End Using
        End If
        Return Result
    End Function
    Friend Shared Function WriteSettings2DB(ByVal Key As String,
                                           ByVal Key_1 As String,
                                           ByVal Value As String,
                                           ByVal Value_1 As String,
                                           ByVal Database As clsDBconnectLocal.SelectDatabase,
                                           ByVal DbTable As String,
                                           Optional ByVal Programm As String = "all"
                                           ) As Integer
        Dim query As String = ""
        Dim Value_Old As String = "-"
        Dim Value_Old1 As String = "-"
        Dim Value_Old2 As String = "-"
        Dim QueryResultInteger As Integer = 0
        Try
            If Helper_Convert.ConvertToString(DbTable, False, "") <> "" Then
                Using db_ws2db1 As New clsDBconnect
                    If db_ws2db1.connect(Database) Then
                        query = "SELECT * FROM `" & DbTable & "` WHERE"
                        query = query & " `Programm` LIKE ?Programm? AND "
                        query = query & " `Key` LIKE ?Key? AND "
                        query = query & " `Key_1` LIKE ?Key_1? "
                        query = query & ";"
                        db_ws2db1.cmd.CommandText = query
                        db_ws2db1.cmd.Parameters.Clear()
                        db_ws2db1.cmd.Parameters.AddWithValue("?Programm?", Programm)
                        db_ws2db1.cmd.Parameters.AddWithValue("?Key?", Key)
                        db_ws2db1.cmd.Parameters.AddWithValue("?Key_1?", Key_1)
                        'Debug.Print(ParameterQuery(db_ws2db1))
                        Using reader_db_ws2db1 As MySqlDataReader = db_ws2db1.cmd.ExecuteReader
                            While reader_db_ws2db1.Read()
                                Application.DoEvents()
                                Value_Old1 = Helper_Convert.ConvertToString(reader_db_ws2db1.Item("Value"), False, "")
                                Value_Old2 = Helper_Convert.ConvertToString(reader_db_ws2db1.Item("Value_1"), False, "")
                                Value_Old = Value_Old1 & Value_Old2
                            End While
                        End Using
                        If String.IsNullOrEmpty(Value_Old1) AndAlso String.IsNullOrEmpty(Value_Old2) Then  ' insert
                            query = "INSERT INTO `" & DbTable & "` "
                            query = query & "("
                            query = query & "`ID`, "
                            query = query & "`TimeStamp`, "
                            query = query & "`Programm`, "
                            query = query & "`Key`, "
                            query = query & "`Key_1`, "
                            query = query & "`Value`, "
                            query = query & "`Value_1`"
                            query = query & ") VALUES ("
                            query = query & "null, "
                            query = query & "?value_1?, "
                            query = query & "?value_2?, "
                            query = query & "?value_3?, "
                            query = query & "?value_4?, "
                            query = query & "?value_5?, "
                            query = query & "?value_6?"
                            query = query & ")"
                            query = query & ";"
                        Else                    ' update
                            query = "UPDATE `" & DbTable & "` SET "
                            query = query & "`TimeStamp` = ?value_1?, "
                            query = query & "`Programm` = ?value_2?, "
                            query = query & "`Key` = ?value_3?, "
                            query = query & "`Key_1` = ?value_4?, "
                            query = query & "`Value` = ?value_5?, "
                            query = query & "`Value_1` = ?value_6?"
                            query = query & " WHERE "
                            query = query & "`Programm` LIKE ?value_2? AND "
                            query = query & "`Key` LIKE ?value_3? AND "
                            query = query & "`Key_1` LIKE ?value_4?"
                            query = query & ";"
                        End If
                        db_ws2db1.cmd.CommandText = query
                        db_ws2db1.cmd.Parameters.Clear()
                        db_ws2db1.cmd.Parameters.AddWithValue("?value_1?", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                        db_ws2db1.cmd.Parameters.AddWithValue("?value_2?", Programm)
                        db_ws2db1.cmd.Parameters.AddWithValue("?value_3?", Key)
                        db_ws2db1.cmd.Parameters.AddWithValue("?value_4?", Key_1)
                        db_ws2db1.cmd.Parameters.AddWithValue("?value_5?", Value)
                        db_ws2db1.cmd.Parameters.AddWithValue("?value_6?", Value_1)
                        'Debug.Print(ParameterQuery(db_ws2db1))
                        QueryResultInteger = db_ws2db1.cmd.ExecuteNonQuery()
                    End If
                End Using
            End If
            Return QueryResultInteger
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False)
            If Helper.IsIDE() Then Stop
            Return 0
        End Try
    End Function
    Friend Shared Function WriteSetting2DB(ByVal SourceProgram As ReadWriteSettingFor,
                                           ByVal Key As String,
                                           ByVal Key_1 As String,
                                           ByVal Value As Object,
                                           ByVal Value_1 As Object,
                                           ByVal Database As clsDBconnectLocal.SelectDatabase,
                                           ByVal DbTable As String,
                                           Optional ByVal ProgramOther As String = ""
                                           ) As Boolean
        Dim ReturnVal As Boolean = False
        Dim query_fmdipwfc1c As String = ""
        Dim ResCount As Integer = 0
        Dim Program As String = ""

        Try
            Select Case SourceProgram
                Case ReadWriteSettingFor.all
                    Program = "all"
                Case ReadWriteSettingFor.Server
                    Program = "Server"
                Case ReadWriteSettingFor.MailServer
                    Program = "MailServer"
                Case ReadWriteSettingFor.Client
                    Program = "Client"
                Case ReadWriteSettingFor.Other
                    Program = ProgramOther
            End Select
            If Helper_Convert.ConvertToString(DbTable, False, "") <> "" Then
                Try
                    Using db_ws2db1 As New clsDBconnect
                        If db_ws2db1.connect(Database) Then
                            query_fmdipwfc1c = "SELECT `id` FROM `" & DbTable & "` WHERE "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Programm` LIKE ?Program? AND "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Key` LIKE ?Key? "
                            If Not String.IsNullOrWhiteSpace(Key_1) Then
                                query_fmdipwfc1c = query_fmdipwfc1c & "AND `Key_1` LIKE ?Key_1? "
                            End If
                            db_ws2db1.cmd.CommandText = query_fmdipwfc1c
                            db_ws2db1.cmd.Parameters.Clear()
                            db_ws2db1.cmd.Parameters.AddWithValue("?Program?", Program)
                            db_ws2db1.cmd.Parameters.AddWithValue("?Key?", Key)
                            db_ws2db1.cmd.Parameters.AddWithValue("?Key_1?", Key_1)
                            'Debug.Print(ParameterQuery(db_ws2db1))
                            Dim total As Integer = Helper_Convert.ConvertToInteger(db_ws2db1.cmd.ExecuteScalar, 0)
                            If total > 0 Then
                                query_fmdipwfc1c = "DELETE FROM `" & DbTable & "` WHERE "
                                query_fmdipwfc1c = query_fmdipwfc1c & "`Programm` LIKE ?Program? AND "
                                query_fmdipwfc1c = query_fmdipwfc1c & "`Key` LIKE ?Key? "
                                If Not String.IsNullOrWhiteSpace(Key_1) Then
                                    query_fmdipwfc1c = query_fmdipwfc1c & "AND `Key_1` LIKE ?Key_1? "
                                End If
                                db_ws2db1.cmd.CommandText = query_fmdipwfc1c
                                db_ws2db1.cmd.Parameters.Clear()
                                db_ws2db1.cmd.Parameters.AddWithValue("?Program?", Program)
                                db_ws2db1.cmd.Parameters.AddWithValue("?Key?", Key)
                                db_ws2db1.cmd.Parameters.AddWithValue("?Key_1?", Key_1)
                                'Debug.Print(ParameterQuery(db_ws2db1))
                                db_ws2db1.cmd.ExecuteNonQuery()
                            End If

                            query_fmdipwfc1c = "INSERT INTO `" & DbTable & "` ("
                            query_fmdipwfc1c = query_fmdipwfc1c & "`ID`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`TimeStamp`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Programm`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Key`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Key_1`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Value`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`Value_1`, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "`uniqueKey` "
                            query_fmdipwfc1c = query_fmdipwfc1c & ") VALUES ("
                            query_fmdipwfc1c = query_fmdipwfc1c & "null, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?TimeStamp?, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?Program?, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?Key?, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?Key_1?, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?Value?, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?Value_1?, "
                            query_fmdipwfc1c = query_fmdipwfc1c & "?uniqueKey? "
                            query_fmdipwfc1c = query_fmdipwfc1c & ")"
                            query_fmdipwfc1c = query_fmdipwfc1c & ";"

                            db_ws2db1.cmd.CommandText = query_fmdipwfc1c
                            db_ws2db1.cmd.Parameters.Clear()
                            db_ws2db1.cmd.Parameters.AddWithValue("?TimeStamp?", Format(Now, "yyyy-MM-dd HH:mm:ss"))
                            db_ws2db1.cmd.Parameters.AddWithValue("?Program?", Program)
                            db_ws2db1.cmd.Parameters.AddWithValue("?Key?", Key)
                            db_ws2db1.cmd.Parameters.AddWithValue("?Key_1?", Key_1)
                            db_ws2db1.cmd.Parameters.AddWithValue("?Value?", Value)
                            db_ws2db1.cmd.Parameters.AddWithValue("?Value_1?", Value_1)
                            db_ws2db1.cmd.Parameters.AddWithValue("?uniqueKey?", Program & Key & Key_1)
                            'Debug.Print(ParameterQuery(db_ws2db1))
                            ResCount = db_ws2db1.cmd.ExecuteNonQuery()

                        End If
                    End Using
                Catch ex As MySqlException
                    Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False, False)
                    If Helper.IsIDE() Then Stop
                End Try
            End If
            If ResCount > 0 Then
                ReturnVal = True
            Else
                ReturnVal = False
            End If
        Catch ex As Exception
            Call ErrorHandling.HandleErrorCatch(ex, Error_Helper.GetCallingProc(), System.Reflection.MethodBase.GetCurrentMethod().Name, Environment.CurrentManagedThreadId, False)
            If Helper.IsIDE() Then Stop
        End Try
        Return ReturnVal

    End Function
#End Region
End Class
