'--------------------------------------------------------------------------------------------------
' StarfieldBenderSS: AppSettings.vb: Class to Save/Load settings to the Registry
'    © 2026 Remus Rigo
'       v1.0.20261127
'--------------------------------------------------------------------------------------------------

Imports Microsoft.Win32

Public Class AppSettings

   Private Const regAppPath As String = "Software\Remus RIGO\StarfieldBenderSS-VB.NET"

   Public Property Speed As Integer = 5           ' 5 = normal speed
   Public Const SpeedMin As Integer = 1
   Public Const SpeedMax As Integer = 10
   Public Const SpeedDefault As Integer = 5

   Public Property ShowShield As Boolean = False

   ' Movement: which side the stars enter from (the ship flies towards that side)
   Public Enum StarMovement
      Random = 0        ' each monitor picks left or right at random
      FromLeft = 1      ' stars stream left to right, the ship faces left
      FromRight = 2     ' stars stream right to left, the ship faces right
   End Enum
   Public Property Movement As StarMovement = StarMovement.Random

   ' SpeedFactor: multiplier for the animation speed (1.0 at the default speed)
   Public ReadOnly Property SpeedFactor As Single
      Get
         Return CSng(Speed) / SpeedDefault
      End Get
   End Property

   '-----------------------------------------------------------------------------------------------
   ' Save
   Public Sub Save()
      Try
         Using key As RegistryKey = Registry.CurrentUser.CreateSubKey(regAppPath)
            If key Is Nothing Then Return

            key.SetValue(NameOf(Speed), Speed, RegistryValueKind.DWord)
            key.SetValue(NameOf(ShowShield), If(ShowShield, 1, 0), RegistryValueKind.DWord)
            key.SetValue(NameOf(Movement), CInt(Movement), RegistryValueKind.DWord)
         End Using
      Catch ex As Exception
         ' Ignore registry errors (e.g. access denied)
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Load: missing, corrupt or out-of-range values fall back to / are clamped to valid values
   Public Sub Load()
      Try
         Using key As RegistryKey = Registry.CurrentUser.OpenSubKey(regAppPath, False)
            If key Is Nothing Then Return ' Nothing saved yet, keep defaults

            Speed = MinMax(key, NameOf(Speed), Speed, SpeedMin, SpeedMax)
            ShowShield = MinMax(key, NameOf(ShowShield), If(ShowShield, 1, 0), 0, 1) = 1
            Movement = CType(MinMax(key, NameOf(Movement), CInt(Movement), StarMovement.Random, StarMovement.FromRight), StarMovement)
         End Using
      Catch ex As Exception
         ' Ignore registry errors, keep defaults
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Delete
   Public Sub Delete()
      Try
         Registry.CurrentUser.DeleteSubKeyTree(regAppPath, False)
      Catch ex As Exception
      End Try
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' IntegerMinMax: reads one DWord value, keeping the default if it is missing or not a number
   Private Shared Function MinMax(key As RegistryKey, name As String, def As Integer, min As Integer, max As Integer) As Integer
      Try
         Dim v As Integer = Convert.ToInt32(key.GetValue(name, def))
         Return Math.Min(max, Math.Max(min, v))
      Catch
         Return def
      End Try
   End Function

End Class
