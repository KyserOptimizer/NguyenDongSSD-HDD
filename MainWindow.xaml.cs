using System.Diagnostics;
using System.Windows;
using NguyenDongDiskOptimizer.Services;

namespace NguyenDongDiskOptimizer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await ScanAsync();
    }

    private void Log(string msg)
    {
        TxtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
        TxtLog.ScrollToEnd();
    }

    private async Task ScanAsync()
    {
        BtnScan.IsEnabled = false;
        TxtDiskCount.Text = "Đang quét...";
        Log("Đang quét ổ cứng vật lý...");
        var disks = await DiskEngine.ScanDisksAsync();
        DiskCardsControl.ItemsSource = disks;
        TxtDiskCount.Text = $"Phát hiện {disks.Count} ổ cứng";
        Log($"Đã phát hiện {disks.Count} ổ cứng.");
        BtnScan.IsEnabled = true;
    }

    private async void BtnScan_Click(object sender, RoutedEventArgs e) => await ScanAsync();

    private async void BtnApplySsd_Click(object sender, RoutedEventArgs e)
    {
        BtnApplySsd.IsEnabled = false;
        Log("=== BẮT ĐẦU ÁP DỤNG TWEAK SSD / NVMe ===");

        if (ChkSsdTrim.IsChecked == true)
            Log(await DiskEngine.OptimizeSsdDeepAsync());

        if (ChkSsdNtfs.IsChecked == true)
            Log(await DiskEngine.ApplyNtfsExtraTweaksAsync());

        if (ChkSsdPrefetch.IsChecked == true)
            Log(await DiskEngine.DisablePrefetchAndSuperfetchAsync());

        if (ChkSsdSched.IsChecked == true)
            Log(await DiskEngine.DisableScheduledDefragAndStorageSenseAsync());

        if (ChkSsdPower.IsChecked == true)
        {
            await DiskEngine.RunPowerShellAsync("powercfg -change -disk-timeout-ac 0; powercfg -change -disk-timeout-dc 0; powercfg /SETACVALUEINDEX SCHEME_CURRENT SUB_PCIEXPRESS ASPM 0; powercfg /SETACTIVE SCHEME_CURRENT");
            Log("[OK] Đã tắt Disk Sleep & PCIe ASPM.");
        }

        if (ChkSsdAnti100.IsChecked == true)
            Log(await DiskEngine.FixDisk100PercentAsync());

        if (ChkSsdHibernate.IsChecked == true)
        {
            await DiskEngine.RunPowerShellAsync("powercfg -h off");
            Log("[OK] Đã tắt Hibernate (bật lại bằng: powercfg -h on).");
        }

        if (ChkSsdClean.IsChecked == true)
            Log(await DiskEngine.CleanTempAndCacheAsync());

        Log("=== HOÀN TẤT TWEAK SSD / NVMe ===");
        BtnApplySsd.IsEnabled = true;
    }

    private async void BtnApplyHdd_Click(object sender, RoutedEventArgs e)
    {
        BtnApplyHdd.IsEnabled = false;
        Log("=== BẮT ĐẦU ÁP DỤNG TWEAK HDD ===");

        if (ChkHddDefrag.IsChecked == true)
            Log(await DiskEngine.OptimizeHddDeepAsync());

        if (ChkHddNtfs.IsChecked == true)
            Log(await DiskEngine.ApplyNtfsExtraTweaksAsync());

        if (ChkHddIndex.IsChecked == true)
            Log(await DiskEngine.DisableIndexingAndAutoPlayHddAsync());

        if (ChkHddPower.IsChecked == true)
        {
            await DiskEngine.RunPowerShellAsync("powercfg -change -disk-timeout-ac 0; powercfg -change -disk-timeout-dc 0");
            Log("[OK] Đã tắt Disk Sleep (tránh đầu đọc park).");
        }

        if (ChkHddAnti100.IsChecked == true)
            Log(await DiskEngine.FixDisk100PercentAsync());

        if (ChkHddSysMain.IsChecked == true)
        {
            await DiskEngine.RunPowerShellAsync("Set-Service -Name 'SysMain' -StartupType Automatic -ErrorAction SilentlyContinue; Start-Service -Name 'SysMain' -ErrorAction SilentlyContinue");
            Log("[OK] Đã giữ/bật lại SysMain cho HDD.");
        }

        if (ChkHddSched.IsChecked == true)
            Log(await DiskEngine.DisableScheduledDefragAndStorageSenseAsync());

        if (ChkHddClean.IsChecked == true)
            Log(await DiskEngine.CleanTempAndCacheAsync());

        Log("=== HOÀN TẤT TWEAK HDD ===");
        BtnApplyHdd.IsEnabled = true;
    }

    private async void BtnFix100_Click(object sender, RoutedEventArgs e)
    {
        BtnFix100Hdd.IsEnabled = false;
        Log("Đang chạy bộ Chống 100% Disk...");
        Log(await DiskEngine.FixDisk100PercentAsync());
        BtnFix100Hdd.IsEnabled = true;
    }

    private async void BtnCleanTemp_Click(object sender, RoutedEventArgs e)
    {
        BtnCleanSsd.IsEnabled = false;
        Log("Đang dọn file rác & Update Cache...");
        Log(await DiskEngine.CleanTempAndCacheAsync());
        BtnCleanSsd.IsEnabled = true;
    }

    private void BtnOpenDfrgui_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start("dfrgui.exe"); } catch { }
    }

    private void BtnClearLog_Click(object sender, RoutedEventArgs e) => TxtLog.Clear();
}
