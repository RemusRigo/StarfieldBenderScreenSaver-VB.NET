'--------------------------------------------------------------------------------------------------
' StarfieldBenderSS: Ship.vb
'    © 2026 Remus Rigo
'       v1.0.20261122
'--------------------------------------------------------------------------------------------------
Public Class Ship

   Public Position As PointF                   ' centre of the ship
   Public Property Scale As Single = 1.0F      ' size multiplier: 1 = full size (1080p screen), smaller in the preview

   Private Const BaseShieldLength As Single = 300      ' nose to tail, at Scale = 1
   Private Const BaseShieldHalfHeight As Single = 80   ' half of the maximum thickness, at Scale = 1

   Public ReadOnly Property ShieldLength As Single
      Get
         Return BaseShieldLength * Scale
      End Get
   End Property

   Public ReadOnly Property ShieldHalfHeight As Single
      Get
         Return BaseShieldHalfHeight * Scale
      End Get
   End Property

   Private Shared ReadOnly rnd As New Random()  ' shared: per-instance generators get the same seed on .NET Framework

   Public Property ShowShield As Boolean = False   ' True = draw the shield outline (for debugging)

   ' the nose points right; the thickest part of the shield is 1/3 of the length behind the nose
   Public ReadOnly Property NoseX As Single
      Get
         Return Position.X + ShieldLength / 3.0F
      End Get
   End Property

   '-----------------------------------------------------------------------------------------------
   ' ShieldHalfHeightAt: half thickness of the shield at a given x (0 outside the shield).
   ' t = 0 at the nose, 1 at the tail. sqrt(t)*(1-t) gives a round nose and a tapered tail;
   ' 0.3849 is its maximum (at t = 1/3), so the result never exceeds ShieldHalfHeight.
   Public Function ShieldHalfHeightAt(x As Single) As Single
      Dim t As Single = (NoseX - x) / ShieldLength
      If t <= 0 OrElse t >= 1 Then Return 0
      Return ShieldHalfHeight * CSng(Math.Sqrt(t) * (1 - t) / 0.3849)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' BendY: where a star travelling in lane laneY is drawn when it is at position x
   ' Each star keeps its natural lane in s.Y, and that value never changes. We only change where it is drawn.
   ' For a star at lane distance d from the ship's centre line, where the shield is h thick at that x, we draw it at distance sqrt(d² + h²)
   Public Function BendY(x As Single, laneY As Single) As Single
      Dim h As Single = ShieldHalfHeightAt(x)
      If h <= 0 Then Return laneY                  ' outside the shield: no bending

      Dim dy As Single = laneY - Position.Y
      Dim d As Single = CSng(Math.Sqrt(dy * dy + h * h))
      If dy >= 0 Then
         Return Position.Y + d                     ' lane below the ship: bend downwards
      Else
         Return Position.Y - d                     ' lane above the ship: bend upwards
      End If
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Proximity: 0 = star is unaffected by the shield, 1 = star skims the shield at its thickest point
   Public Function Proximity(x As Single, laneY As Single) As Single
      Dim h As Single = ShieldHalfHeightAt(x)
      If h <= 0 Then Return 0
      Dim dy As Single = Math.Abs(laneY - Position.Y)
      Return (CSng(Math.Sqrt(dy * dy + h * h)) - dy) / ShieldHalfHeight
   End Function

   Private Sub FlameLayer(g As Graphics, length As Single, halfWidth As Single, c As Color)
      Dim x0 As Single = -40
      Dim pts() As PointF = {
         New PointF(x0, -halfWidth),
         New PointF(x0 - length * 0.5F, -halfWidth * 0.7F),
         New PointF(x0 - length, 0),
         New PointF(x0 - length * 0.5F, halfWidth * 0.7F),
         New PointF(x0, halfWidth)
      }
      Using b As New SolidBrush(c)
         g.FillClosedCurve(b, pts)                      ' smooth teardrop through the 5 points
      End Using
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' DrawFlame: engine fire behind the nozzle (local coordinates, flame points to -x)
   Private Sub DrawFlame(g As Graphics)
      Dim len As Single = 34 + rnd.Next(0, 26)          ' new length every frame = flicker
      FlameLayer(g, len, 7, Color.FromArgb(210, 255, 110, 0))            ' outer: orange
      FlameLayer(g, len * 0.65F, 4.5F, Color.FromArgb(230, 255, 210, 50)) ' middle: yellow
      FlameLayer(g, len * 0.35F, 2.5F, Color.FromArgb(255, 255, 255, 235)) ' core: white-hot
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' Draw: the shield and the ship
   Public Sub Draw(g As Graphics)
      If ShowShield Then
         'shield outline: upper edge from nose to tail, lower edge back again
         Const Steps As Integer = 60
         Dim pts((Steps + 1) * 2 - 1) As PointF
         For i As Integer = 0 To Steps
            Dim x As Single = NoseX - ShieldLength * i / Steps
            Dim h As Single = ShieldHalfHeightAt(x)
            pts(i) = New PointF(x, Position.Y - h)
            pts(pts.Length - 1 - i) = New PointF(x, Position.Y + h)
         Next

         Using b As New SolidBrush(Color.FromArgb(30, 80, 160, 255))
            g.FillPolygon(b, pts)
         End Using
         Using p As New Pen(Color.FromArgb(160, 100, 180, 255), 2)
            g.DrawPolygon(p, pts)
         End Using
      End If

      ' ship, drawn in local coordinates: (0,0) is the centre, the nose points right (+x)
      Dim st As Drawing2D.GraphicsState = g.Save()
      g.TranslateTransform(Position.X, Position.Y)
      g.ScaleTransform(Scale, Scale)

      Dim wingUp() As PointF = {New PointF(12, -6), New PointF(-20, -32), New PointF(-32, -32), New PointF(-20, -6)}
      Dim wingDn() As PointF = {New PointF(12, 6), New PointF(-20, 32), New PointF(-32, 32), New PointF(-20, 6)}
      Dim hull() As PointF = {
         New PointF(50, 0), New PointF(32, -6), New PointF(0, -10), New PointF(-30, -10),
         New PointF(-38, -6), New PointF(-38, 6), New PointF(-30, 10), New PointF(0, 10), New PointF(32, 6)
      }

      Using outline As New Pen(Color.FromArgb(40, 45, 60), 1)

         ' wings (behind the hull)
         Using wb As New SolidBrush(Color.FromArgb(110, 115, 135))
            g.FillPolygon(wb, wingUp)
            g.DrawPolygon(outline, wingUp)
            g.FillPolygon(wb, wingDn)
            g.DrawPolygon(outline, wingDn)
         End Using

         ' engine glow and nozzle at the back
         Using gb As New SolidBrush(Color.FromArgb(200, 255, 140, 40))
            g.FillEllipse(gb, -50, -5, 10, 10)
         End Using

         ' engine flame and nozzle at the back (the nozzle is drawn on top of the flame's start)
         DrawFlame(g)

         Using nb As New SolidBrush(Color.FromArgb(50, 55, 70))
            g.FillRectangle(nb, -44, -6, 7, 12)
         End Using

         ' hull: metallic gradient, light on top and dark on the bottom
         Using hb As New Drawing2D.LinearGradientBrush(New RectangleF(-38, -10, 88, 20), Color.Gainsboro, Color.DimGray, 90.0F)
            g.FillPolygon(hb, hull)
         End Using
         g.DrawPolygon(outline, hull)

         ' cockpit
         Using cb As New SolidBrush(Color.FromArgb(220, 110, 190, 255))
            g.FillEllipse(cb, 8, -4, 24, 8)
         End Using

      End Using

      g.Restore(st)
   End Sub

End Class