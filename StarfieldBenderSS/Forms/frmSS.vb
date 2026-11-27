'--------------------------------------------------------------------------------------------------
' StarfieldBenderSS: frmSS.vb
'    © 2026 Remus Rigo
'       v1.0.20261127
'--------------------------------------------------------------------------------------------------

Imports StarfieldBenderSS.API

Public Class frmSS

#Region "Data"

   Private ReadOnly stars As New List(Of Star)
   Private Const StarCount As Integer = 1000      ' on a 1920x1080 screen (fewer on smaller screens / the preview)

   ' sceneScale: 1 on a 1080p (or larger) screen, smaller in the preview monitor.
   ' The ship, the shield and the star speeds/trails are multiplied by it.
   Private Const ReferenceHeight As Single = 1080
   Private sceneScale As Single = 1.0F

   Private ReadOnly ship As New Ship With {.ShowShield = cfg.ShowShield}

   ' Shared: one generator for all monitors. On .NET Framework each New Random() is seeded from the clock,
   ' so forms created at the same moment would get identical star fields
   Private Shared ReadOnly rnd As New Random()

   ' True = stars enter from the left and the ship faces left (the scene is mirrored horizontally)
   Private ReadOnly _flipped As Boolean = PickFlipped()

   '-----------------------------------------------------------------------------------------------
   ' PickFlipped: direction from the Movement setting; Random picks one per monitor
   Private Shared Function PickFlipped() As Boolean
      Select Case cfg.Movement
         Case AppSettings.StarMovement.FromLeft : Return True
         Case AppSettings.StarMovement.FromRight : Return False
         Case Else : Return rnd.Next(2) = 1
      End Select
   End Function

   ' ship wandering: it steers smoothly towards a random waypoint and picks a new one when it gets close
   Private shipVel As PointF                      ' current velocity, pixels per tick
   Private shipTarget As PointF                   ' current waypoint

   Private mouseStart As Point? = Nothing         ' Nothing until the first MouseMove

   Private ReadOnly _screenBounds As Rectangle    ' the monitor this form must cover (preview: the parent's client area)
   Private ReadOnly _previewHandle As IntPtr = IntPtr.Zero

   Private ReadOnly Property IsPreview As Boolean
      Get
         Return _previewHandle <> IntPtr.Zero
      End Get
   End Property

   '-----------------------------------------------------------------------------------------------
   ' CreateParams: in preview mode the window is created directly as a child of the preview monitor
   Protected Overrides ReadOnly Property CreateParams As CreateParams
      Get
         Dim cp As CreateParams = MyBase.CreateParams
         If IsPreview Then
            cp.Parent = _previewHandle
            cp.Style = (cp.Style And Not WS_POPUP) Or WS_CHILD
            cp.X = 0
            cp.Y = 0
            cp.Width = _screenBounds.Width
            cp.Height = _screenBounds.Height
         End If
         Return cp
      End Get
   End Property

#End Region

#Region "Constructor"

   Public Sub New()
      Me.New(Screen.PrimaryScreen.Bounds)
   End Sub

   Public Sub New(bounds As Rectangle)
      InitializeComponent()
      _screenBounds = bounds
      ' border style and scaling must be set BEFORE the bounds: changing FormBorderStyle later keeps the
      ' ClientSize and shrinks the window, leaving an uncovered strip at the bottom/right of the screen
      Me.AutoScaleMode = AutoScaleMode.None
      Me.FormBorderStyle = FormBorderStyle.None
      Me.StartPosition = FormStartPosition.Manual
      Me.WindowState = FormWindowState.Normal
      Me.ShowInTaskbar = False                     ' set before the handle exists: changing it later recreates the window
      Me.Bounds = bounds
   End Sub

   Public Sub InitData()
      Dim w As Integer = Math.Max(1, Me.ClientSize.Width)
      Dim h As Integer = Math.Max(1, Me.ClientSize.Height)

      ' only shrink (small screens, preview); large screens keep the full-size look
      sceneScale = Math.Min(1.0F, h / ReferenceHeight)
      ship.Scale = sceneScale

      ' same star density as on a 1080p screen, at least a few dozen stars
      Dim areaRatio As Double = Math.Min(1.0, (w * h) / (1920.0 * 1080.0))
      Dim count As Integer = Math.Max(60, CInt(StarCount * areaRatio))

      For i As Integer = 1 To count
         Dim s As New Star
         s.X = rnd.Next(0, Me.ClientSize.Width)
         s.Y = rnd.Next(0, Me.ClientSize.Height)
         s.Speed = CSng(rnd.NextDouble() * 9 + 2)   ' 2..11
         stars.Add(s)
      Next

      ' random start position and first waypoint, so each monitor's ship is somewhere else
      ship.Position = RandomWaypoint()
      shipTarget = RandomWaypoint()
      shipVel = PointF.Empty
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' RandomWaypoint: a random point in the middle part of the screen (the shield stays mostly visible)
   Private Function RandomWaypoint() As PointF
      Dim sw As Single = Me.ClientSize.Width
      Dim sh As Single = Me.ClientSize.Height
      Return New PointF(sw * CSng(0.2 + rnd.NextDouble() * 0.6), sh * CSng(0.15 + rnd.NextDouble() * 0.7))
   End Function

#End Region

#Region "Preview"
   '-----------------------------------------------------------------------------------------------
   ' Preview constructor: draw inside the small monitor of the Screen Saver Settings dialog
   Public Sub New(previewHandle As IntPtr)
      Me.New(PreviewRect(previewHandle))
      _previewHandle = previewHandle
   End Sub

   Private Shared Function PreviewRect(hWnd As IntPtr) As Rectangle
      Dim r As RECT
      GetClientRect(hWnd, r)
      Return New Rectangle(0, 0, r.Right - r.Left, r.Bottom - r.Top)
   End Function

#End Region

#Region "Form lifecycle"

   '-----------------------------------------------------------------------------------------------
   ' frmSS: Load
   Private Sub frmSS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      With Me
         .BackColor = Color.Black
         .DoubleBuffered = True
         .KeyPreview = True
      End With

      If IsPreview Then
         ' WinForms may park the child window under its own hidden window: attach it to the preview monitor
         ' (no TopMost and no hidden cursor in preview mode)
         SetParent(Me.Handle, _previewHandle)
         Me.Bounds = PreviewRect(_previewHandle)
         Return
      End If

#If Not DEBUG Then
      Me.TopMost = True
#End If
      Me.Bounds = _screenBounds                  ' re-apply in case anything resized the window
      Cursor.Hide()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmSS: Shown
   Private Sub frmSS_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
      InitData()
      tmr.Interval = 16
      tmr.Enabled = True
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmSS: FormClosed
   Private Sub frmSS_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
      tmr.Enabled = False
      Cursor.Show()
      Application.Exit()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmSS: DpiChanged
   ' One form per monitor. With mixed scaling (e.g. 100% + 150%) WinForms would rescale/move the window
   ' and leave gaps. Cancel that and keep covering exactly this form's monitor.
   Private Sub frmSS_DpiChanged(sender As Object, e As DpiChangedEventArgs) Handles MyBase.DpiChanged
      If IsPreview Then Return
      e.Cancel = True
      Me.Bounds = _screenBounds
   End Sub

#End Region

#Region "Animation"

   '-----------------------------------------------------------------------------------------------
   ' tmr: Tick
   ' update the points and request a repaint
   Private Sub tmr_Tick(sender As Object, e As EventArgs) Handles tmr.Tick
      ' preview: exit when the Screen Saver Settings dialog closes or switches to another screensaver
      If IsPreview AndAlso Not IsWindow(_previewHandle) Then
         Me.Close()
         Return
      End If

      Dim speed As Single = cfg.SpeedFactor          ' 0.2 .. 2.0, 1.0 = default
      MoveShip(speed)

      For Each s As Star In stars
         s.X -= s.Speed * speed * sceneScale
         If s.X < 0 Then
            s.X = Me.ClientSize.Width
            s.Y = rnd.Next(0, Me.ClientSize.Height)
         End If
      Next

      Me.Invalidate()                                      'request a repaint of the form
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' MoveShip: random wandering. The velocity turns gradually towards the waypoint (smooth curves),
   ' and a new random waypoint is picked once the ship gets close to the current one.
   Private Sub MoveShip(speed As Single)
      Dim sh As Single = Me.ClientSize.Height
      Dim maxSpeed As Single = sh * 0.0025F * speed     ' scales with the screen (also works in the small preview)
      Const Steer As Single = 0.015F                    ' how fast the ship turns: smaller = wider curves

      Dim dx As Single = shipTarget.X - ship.Position.X
      Dim dy As Single = shipTarget.Y - ship.Position.Y
      Dim dist As Single = CSng(Math.Sqrt(dx * dx + dy * dy))

      If dist < sh * 0.08F Then
         shipTarget = RandomWaypoint()
         Return
      End If

      ' desired velocity: full speed straight at the waypoint; blend the current velocity towards it
      Dim desX As Single = dx / dist * maxSpeed
      Dim desY As Single = dy / dist * maxSpeed
      shipVel = New PointF(shipVel.X + (desX - shipVel.X) * Steer, shipVel.Y + (desY - shipVel.Y) * Steer)

      ship.Position = New PointF(ship.Position.X + shipVel.X, ship.Position.Y + shipVel.Y)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmSS: Paint
   Private Sub frmSS_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
      e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

      ' flipped: mirror everything horizontally, so the ship flies to the left and the stars stream to the right
      If _flipped Then
         e.Graphics.TranslateTransform(Me.ClientSize.Width, 0)
         e.Graphics.ScaleTransform(-1, 1)
      End If

      For Each s As Star In stars
         Dim c As Integer = CInt(80 + s.Speed * 16)    ' faster = brighter
         If c > 255 Then c = 255

         Dim g As Single = ship.Proximity(s.X, s.Y)    ' 0 = far from the shield, 1 = skimming it
         Dim r As Integer = CInt(c + (255 - c) * g)    ' near the shield the colour turns white

         ' Using p As New Pen(Color.FromArgb(c, c, 255))
         'e.Graphics.DrawLine(p, s.X, s.Y, s.X + s.Speed * 2, s.Y)  ' short streak

         Using p As New Pen(Color.FromArgb(r, r, 255), 1 + g * 1.5F)
            Dim x2 As Single = s.X + s.Speed * 4 * sceneScale   ' longer trail
            e.Graphics.DrawLine(p, s.X, ship.BendY(s.X, s.Y), x2, ship.BendY(x2, s.Y))
         End Using
      Next

      ship.Draw(e.Graphics)
   End Sub

#End Region

#Region "Keyboard/Mouse Movement"

   '-----------------------------------------------------------------------------------------------
   ' frmSS: KeyDown
   Private Sub frmSS_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
      If IsPreview Then Return
      Me.Close()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmSS: MouseDown
   Private Sub frmSS_MouseDown(sender As Object, e As MouseEventArgs) Handles MyBase.MouseDown
      If IsPreview Then Return
      Me.Close()
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' frmSS: MouseMove
   Private Sub frmSS_MouseMove(sender As Object, e As MouseEventArgs) Handles MyBase.MouseMove
      If IsPreview Then Return

      ' remember the first position
      If Not mouseStart.HasValue Then
         mouseStart = e.Location
         Return
      End If

      ' exit if the mouse moved more than 4 pixels
      Dim start As Point = mouseStart.Value
      If Math.Abs(e.X - start.X) > 4 OrElse Math.Abs(e.Y - start.Y) > 4 Then
         Me.Close()
      End If
   End Sub

#End Region

End Class
