using PolygonPaint;
using System;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;

public class Data : INotifyPropertyChanged
{
    private int? newX, newY, moveX, moveY, movePointX, movePointY, centerX, centerY;
    private double? rotationAngle, sx, sy;
    private string? action = "Przesuwanie";
    private Key? pressedKey;
    private Ellipse? editedCircle;
    private Polygon? editedPolygon;

    public int? NewX
    {
        get => newX;
        set
        {
            if (newX != value)
            {
                newX = value;
                OnPropertyChanged(nameof(NewX));
            }
        }
    }

    public int? NewY
    {
        get => newY;
        set
        {
            if (newY != value)
            {
                newY = value;
                OnPropertyChanged(nameof(NewY));
            }
        }
    }

    public int? MoveX
    {
        get => moveX;
        set
        {
            if (moveX != value)
            {
                moveX = value;
                OnPropertyChanged(nameof(MoveX));
            }
        }
    }

    public int? MoveY
    {
        get => moveY;
        set
        {
            if (moveY != value)
            {
                moveY = value;
                OnPropertyChanged(nameof(MoveY));
            }
        }
    }

    public int? MovePointX {
        get => movePointX;
        set {
            if (movePointX != value) {
                movePointX = value;
                OnPropertyChanged(nameof(MovePointX));
            }
        }
    }

    public int? MovePointY {
        get => movePointY;
        set {
            if (movePointY != value) {
                movePointY = value;
                OnPropertyChanged(nameof(MovePointY));
            }
        }
    }

    public Ellipse? EditedCircle {
        get => editedCircle;
        set {
            if (editedCircle != value) {
                editedCircle = value;
                OnPropertyChanged(nameof(EditedCircle));
            }
        }
    }

    public Polygon? EditedPolygon {
        get => editedPolygon;
        set {
            if (editedPolygon != value) {
                editedPolygon = value;
                OnPropertyChanged(nameof(EditedPolygon));
            }
        }
    }

    public double? RotationAngle {
        get => rotationAngle;
        set {
            if (rotationAngle != value) {
                rotationAngle = value;
                OnPropertyChanged(nameof(RotationAngle));
            }
        }
    }

    public int? CenterX {
        get => centerX;
        set {
            if (centerX != value) {
                centerX = value;
                OnPropertyChanged(nameof(CenterX));
            }
        }
    }

    public int? CenterY {
        get => centerY;
        set {
            if (centerY != value) {
                centerY = value;
                OnPropertyChanged(nameof(CenterY));
            }
        }
    }

    public double? Sx {
        get => sx;
        set {
            if (sx != value) {
                sx = value;
                OnPropertyChanged(nameof(Sx));
            }
        }
    }

    public double? Sy {
        get => sy;
        set {
            if (sy != value) {
                sy = value;
                OnPropertyChanged(nameof(Sy));
            }
        }
    }

    public Key? PressedKey {
        get => pressedKey;
        set {
            if (pressedKey != value) {
                pressedKey = value;
                OnPropertyChanged(nameof(PressedKey));
            }
        }
    }

    public string? Action {
        get => action;
        set {
            if (action != value) {
                action = value;
                OnPropertyChanged(nameof(Action));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        if (action != null) {
            if (action.Contains("Przesuwanie")) {
                action = "Przesuwanie";
            } else if (action.Contains("Obracanie")) {
                action = "Obracanie";
            } else if (action.Contains("Skalowanie")) {
                action = "Skalowanie";
            }
        }

        if (centerX != null && centerY != null && MainWindow.Instance != null) {
            MainWindow.Instance.UpdateCenter((double)centerX, (double)centerY);
        }
    }
}