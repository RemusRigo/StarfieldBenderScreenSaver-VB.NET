<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCfg
   Inherits System.Windows.Forms.Form

   'Form overrides dispose to clean up the component list.
   <System.Diagnostics.DebuggerNonUserCode()> _
   Protected Overrides Sub Dispose(ByVal disposing As Boolean)
      Try
         If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
         End If
      Finally
         MyBase.Dispose(disposing)
      End Try
   End Sub

   'Required by the Windows Form Designer
   Private components As System.ComponentModel.IContainer

   'NOTE: The following procedure is required by the Windows Form Designer
   'It can be modified using the Windows Form Designer.
   'Do not modify it using the code editor.
   <System.Diagnostics.DebuggerStepThrough()> _
   Private Sub InitializeComponent()
      btnOk = New Button()
      btnCancel = New Button()
      tbSpeed = New TrackBar()
      lblSpeed = New Label()
      chkBoxShield = New CheckBox()
      rBtnMomementRnd = New RadioButton()
      rBtnMomementLeft = New RadioButton()
      rBtnMomementRight = New RadioButton()
      lblMovement = New Label()
      CType(tbSpeed, ComponentModel.ISupportInitialize).BeginInit()
      SuspendLayout()
      ' 
      ' btnOk
      ' 
      btnOk.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnOk.DialogResult = DialogResult.OK
      btnOk.Location = New Point(521, 175)
      btnOk.Name = "btnOk"
      btnOk.Size = New Size(35, 23)
      btnOk.TabIndex = 9
      btnOk.Text = "&Ok"
      btnOk.UseVisualStyleBackColor = True
      ' 
      ' btnCancel
      ' 
      btnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.Location = New Point(562, 175)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(60, 23)
      btnCancel.TabIndex = 10
      btnCancel.Text = "&Cancel"
      btnCancel.UseVisualStyleBackColor = True
      ' 
      ' tbSpeed
      ' 
      tbSpeed.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
      tbSpeed.Location = New Point(112, 35)
      tbSpeed.Name = "tbSpeed"
      tbSpeed.Size = New Size(510, 45)
      tbSpeed.TabIndex = 14
      ' 
      ' lblSpeed
      ' 
      lblSpeed.AutoSize = True
      lblSpeed.Location = New Point(3, 35)
      lblSpeed.Name = "lblSpeed"
      lblSpeed.Size = New Size(39, 15)
      lblSpeed.TabIndex = 13
      lblSpeed.Text = "Speed"
      ' 
      ' chkBoxShield
      ' 
      chkBoxShield.AutoSize = True
      chkBoxShield.Location = New Point(3, 3)
      chkBoxShield.Name = "chkBoxShield"
      chkBoxShield.Size = New Size(90, 19)
      chkBoxShield.TabIndex = 15
      chkBoxShield.Text = "Show Shield"
      chkBoxShield.UseVisualStyleBackColor = True
      ' 
      ' rBtnMomementRnd
      ' 
      rBtnMomementRnd.AutoSize = True
      rBtnMomementRnd.Location = New Point(112, 70)
      rBtnMomementRnd.Name = "rBtnMomementRnd"
      rBtnMomementRnd.Size = New Size(70, 19)
      rBtnMomementRnd.TabIndex = 16
      rBtnMomementRnd.TabStop = True
      rBtnMomementRnd.Text = "Random"
      rBtnMomementRnd.UseVisualStyleBackColor = True
      ' 
      ' rBtnMomementLeft
      ' 
      rBtnMomementLeft.AutoSize = True
      rBtnMomementLeft.Location = New Point(188, 70)
      rBtnMomementLeft.Name = "rBtnMomementLeft"
      rBtnMomementLeft.Size = New Size(73, 19)
      rBtnMomementLeft.TabIndex = 17
      rBtnMomementLeft.TabStop = True
      rBtnMomementLeft.Text = "From left"
      rBtnMomementLeft.UseVisualStyleBackColor = True
      ' 
      ' rBtnMomementRight
      ' 
      rBtnMomementRight.AutoSize = True
      rBtnMomementRight.Location = New Point(267, 70)
      rBtnMomementRight.Name = "rBtnMomementRight"
      rBtnMomementRight.Size = New Size(81, 19)
      rBtnMomementRight.TabIndex = 18
      rBtnMomementRight.TabStop = True
      rBtnMomementRight.Text = "From right"
      rBtnMomementRight.UseVisualStyleBackColor = True
      ' 
      ' lblMovement
      ' 
      lblMovement.AutoSize = True
      lblMovement.Location = New Point(3, 74)
      lblMovement.Name = "lblMovement"
      lblMovement.Size = New Size(68, 15)
      lblMovement.TabIndex = 19
      lblMovement.Text = "Movement:"
      ' 
      ' frmCfg
      ' 
      AcceptButton = btnOk
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      CancelButton = btnCancel
      ClientSize = New Size(624, 201)
      Controls.Add(lblMovement)
      Controls.Add(rBtnMomementRight)
      Controls.Add(rBtnMomementLeft)
      Controls.Add(rBtnMomementRnd)
      Controls.Add(chkBoxShield)
      Controls.Add(tbSpeed)
      Controls.Add(lblSpeed)
      Controls.Add(btnCancel)
      Controls.Add(btnOk)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmCfg"
      Text = "Settings"
      CType(tbSpeed, ComponentModel.ISupportInitialize).EndInit()
      ResumeLayout(False)
      PerformLayout()
   End Sub
   Friend WithEvents btnOk As Button
   Friend WithEvents btnCancel As Button
   Friend WithEvents tbSpeed As TrackBar
   Friend WithEvents lblSpeed As Label
   Friend WithEvents chkBoxShield As CheckBox
   Friend WithEvents rBtnMomementRnd As RadioButton
   Friend WithEvents rBtnMomementLeft As RadioButton
   Friend WithEvents rBtnMomementRight As RadioButton
   Friend WithEvents lblMovement As Label
End Class
