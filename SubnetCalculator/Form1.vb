Option Strict On

Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Windows.Forms

Public Enum CidrPrefix As Integer
    Cidr8 = 8
    Cidr9 = 9
    Cidr10 = 10
    Cidr11 = 11
    Cidr12 = 12
    Cidr13 = 13
    Cidr14 = 14
    Cidr15 = 15
    Cidr16 = 16
    Cidr17 = 17
    Cidr18 = 18
    Cidr19 = 19
    Cidr20 = 20
    Cidr21 = 21
    Cidr22 = 22
    Cidr23 = 23
    Cidr24 = 24
    Cidr25 = 25
    Cidr26 = 26
    Cidr27 = 27
    Cidr28 = 28
    Cidr29 = 29
    Cidr30 = 30
    Cidr31 = 31
    Cidr32 = 32
End Enum

Public Class Form1
    Private Const Ipv4BitCount As Integer = 32
    Private Const ReservedHostCount As ULong = 2UL

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IpPrefixComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        AnyClassRadioButton.Checked = True
        PopulateCidrPrefixes(8)
        ClearResults()
        AcceptButton = CalculateSubnetButton
    End Sub

    Private Sub PopulateCidrPrefixes(minPrefix As Integer)
        IpPrefixComboBox.Items.Clear()
        For Each prefix As CidrPrefix In [Enum].GetValues(GetType(CidrPrefix))
            If CInt(prefix) >= minPrefix Then
                IpPrefixComboBox.Items.Add("/" & CInt(prefix).ToString(CultureInfo.InvariantCulture))
            End If
        Next
        IpPrefixComboBox.SelectedIndex = 0
    End Sub

    Private Sub IpClass_CheckedChanged(sender As Object, e As EventArgs) _
        Handles AnyClassRadioButton.CheckedChanged, ClassARadioButton.CheckedChanged,
                ClassBRadioButton.CheckedChanged, ClassCRadioButton.CheckedChanged
        If Not DirectCast(sender, RadioButton).Checked Then Return
        Dim minimum As Integer = 8
        If ClassBRadioButton.Checked Then minimum = 16
        If ClassCRadioButton.Checked Then minimum = 24
        PopulateCidrPrefixes(minimum)
    End Sub

    Private Sub CalculateSubnetButton_Click(sender As Object, e As EventArgs) Handles CalculateSubnetButton.Click
        Dim address As ULong
        Dim octets As Byte() = Nothing
        If Not TryReadIpv4(IpAddressTextBox.Text, address, octets) Then
            ClearResults()
            MessageBox.Show(Me, "Masukkan alamat IPv4 yang valid, contoh: 192.168.1.10",
                            "Input tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            IpAddressTextBox.Focus()
            Return
        End If
        If IpPrefixComboBox.SelectedItem Is Nothing Then Return

        Dim prefix As Integer = Integer.Parse(
            IpPrefixComboBox.SelectedItem.ToString().TrimStart("/"c),
            CultureInfo.InvariantCulture)
        Dim total As ULong = 1UL << (Ipv4BitCount - prefix)
        Dim hostMask As ULong = total - 1UL
        Dim mask As ULong = &HFFFFFFFFUL Xor hostMask
        Dim network As ULong = address And mask
        Dim broadcast As ULong = network Or hostMask

        Dim firstHost As ULong = network
        Dim lastHost As ULong = broadcast
        Dim usable As ULong = total
        If prefix <= 30 Then
            firstHost += 1UL
            lastHost -= 1UL
            usable -= ReservedHostCount
        End If

        Dim ipType As String = GetIpType(octets)
        IpCidrValueLabel.Text = ToIpv4(address) & "/" & prefix.ToString()
        SubnetMaskValueLabel.Text = ToIpv4(mask)
        NetworkAddressValueLabel.Text = ToIpv4(network)
        BroadcastAddressValueLabel.Text = If(prefix >= 31, "N/A", ToIpv4(broadcast))
        FirstHostValueLabel.Text = ToIpv4(firstHost)
        LastHostValueLabel.Text = ToIpv4(lastHost)
        TotalIpValueLabel.Text = total.ToString(CultureInfo.InvariantCulture)
        ValidHostsValueLabel.Text = usable.ToString(CultureInfo.InvariantCulture)
        IpTypeValueLabel.Text = ipType
        IpClassValueLabel.Text = GetIpClass(octets(0))
        IpTypeBadgeLabel.Text = ipType
        CopyResultsButton.Enabled = True
    End Sub

    Private Shared Function TryReadIpv4(input As String, ByRef address As ULong,
                                       ByRef octets As Byte()) As Boolean
        Dim parts As String() = input.Trim().Split("."c)
        If parts.Length <> 4 Then Return False
        octets = New Byte(3) {}
        address = 0UL
        For index As Integer = 0 To 3
            If Not Regex.IsMatch(parts(index), "\A(?:0|[1-9][0-9]{0,2})\z") Then Return False
            If Not Byte.TryParse(parts(index), NumberStyles.None,
                                 CultureInfo.InvariantCulture, octets(index)) Then Return False
            address = (address << 8) Or CULng(octets(index))
        Next
        Return True
    End Function

    Private Shared Function ToIpv4(value As ULong) As String
        Return String.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}",
                             (value >> 24) And 255UL, (value >> 16) And 255UL,
                             (value >> 8) And 255UL, value And 255UL)
    End Function

    Private Shared Function GetIpType(bytes As Byte()) As String
        If bytes(0) = 10 OrElse
           (bytes(0) = 172 AndAlso bytes(1) >= 16 AndAlso bytes(1) <= 31) OrElse
           (bytes(0) = 192 AndAlso bytes(1) = 168) Then Return "Private"
        If bytes(0) = 127 Then Return "Loopback"
        If bytes(0) = 169 AndAlso bytes(1) = 254 Then Return "Link-local"
        If bytes(0) >= 224 AndAlso bytes(0) <= 239 Then Return "Multicast"
        If bytes(0) = 0 OrElse bytes(0) >= 240 Then Return "Reserved"
        Return "Public"
    End Function

    Private Shared Function GetIpClass(firstOctet As Byte) As String
        Select Case CInt(firstOctet)
            Case 0 : Return "Reserved"
            Case 1 To 126 : Return "Class A"
            Case 127 : Return "Loopback"
            Case 128 To 191 : Return "Class B"
            Case 192 To 223 : Return "Class C"
            Case 224 To 239 : Return "Class D"
            Case Else : Return "Class E"
        End Select
    End Function

    Private Function FormatResultsText() As String
        Return String.Join(Environment.NewLine, New String() {
            "IP/CIDR   : " & IpCidrValueLabel.Text,
            "Mask      : " & SubnetMaskValueLabel.Text,
            "Network   : " & NetworkAddressValueLabel.Text,
            "Broadcast : " & BroadcastAddressValueLabel.Text,
            "Host Awal : " & FirstHostValueLabel.Text,
            "Host Akhir: " & LastHostValueLabel.Text,
            "Total IP  : " & TotalIpValueLabel.Text,
            "Usable    : " & ValidHostsValueLabel.Text,
            "Jenis     : " & IpTypeValueLabel.Text,
            "Class     : " & IpClassValueLabel.Text
        })
    End Function

    Private Sub CopyResultsButton_Click(sender As Object, e As EventArgs) Handles CopyResultsButton.Click
        If Not CopyResultsButton.Enabled Then Return
        Try
            Clipboard.SetDataObject(FormatResultsText(), True, 5, 100)
            MessageBox.Show(Me, "Hasil perhitungan telah berhasil disalin.",
                            "Salin Hasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As System.Runtime.InteropServices.ExternalException
            MessageBox.Show(Me, "Clipboard sedang digunakan. Silakan coba salin hasil lagi.",
                            "Gagal menyalin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ClearResults()
        CopyResultsButton.Enabled = False
        IpCidrValueLabel.Text = "-"
        SubnetMaskValueLabel.Text = "-"
        NetworkAddressValueLabel.Text = "-"
        BroadcastAddressValueLabel.Text = "-"
        FirstHostValueLabel.Text = "-"
        LastHostValueLabel.Text = "-"
        TotalIpValueLabel.Text = "-"
        ValidHostsValueLabel.Text = "-"
        IpTypeValueLabel.Text = "-"
        IpClassValueLabel.Text = "-"
        IpTypeBadgeLabel.Text = "-"
    End Sub

    Private Sub ResetToolStripMenuItem_Click(sender As Object, e As EventArgs) _
        Handles ResetToolStripMenuItem.Click
        IpAddressTextBox.Clear()
        AnyClassRadioButton.Checked = True
        PopulateCidrPrefixes(8)
        ClearResults()
        IpAddressTextBox.Focus()
    End Sub

    Private Sub KeluarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KeluarToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub TentangAplikasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TentangAplikasiToolStripMenuItem.Click
        Using aboutDialog As New AboutAppDialogForm()
            aboutDialog.ShowDialog(Me)
        End Using
    End Sub
End Class

