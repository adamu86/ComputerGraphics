using System.ComponentModel;

public class HB : INotifyPropertyChanged {
    private bool isExpand = true, isEqualize, isManual, isPercentBlackSelection, isMeanIterativeSelection, isEntropySelection;
    private double manualValue = 0, pbsValue = 0, misValue = 0, esValue = 0;

    public bool IsExpand {
        get => isExpand;
        set {
            isExpand = value;
            OnPropertyChanged(nameof(IsExpand));
        }
    }

    public bool IsEqualize {
        get => isEqualize;
        set {
            isEqualize = value;
            OnPropertyChanged(nameof(IsEqualize));
        }
    }

    public bool IsManual {
        get => isManual;
        set {
            isManual = value;
            OnPropertyChanged(nameof(IsManual));
        }
    }

    public double ManualValue {
        get => manualValue;
        set {
            manualValue = value;
            OnPropertyChanged(nameof(ManualValue));
        }
    }

    public bool IsPercentBlackSelection {
        get => isPercentBlackSelection;
        set {
            isPercentBlackSelection = value;
            OnPropertyChanged(nameof(IsPercentBlackSelection));
        }
    }

    public double PBSValue {
        get => pbsValue;
        set {
            pbsValue = value;
            OnPropertyChanged(nameof(PBSValue));
        }
    }

    public bool IsMeanIterativeSelection {
        get => isMeanIterativeSelection;
        set {
            isMeanIterativeSelection = value;
            OnPropertyChanged(nameof(IsMeanIterativeSelection));
        }
    }

    public double MISValue {
        get => misValue;
        set {
            misValue = value;
            OnPropertyChanged(nameof(MISValue));
        }
    }

    public bool IsEntropySelection {
        get => isEntropySelection;
        set {
            isEntropySelection = value;
            OnPropertyChanged(nameof(IsEntropySelection));
        }
    }

    public double ESValue {
        get => esValue;
        set {
            esValue = value;
            OnPropertyChanged(nameof(ESValue));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}