namespace BVMNScreenGuard;

static class Program
{
    private const string MutexName = "BVMNScreenGuard_SingleInstance_Mutex";

    [STAThread]
    static void Main()
    {
        using var mutex = new Mutex(true, MutexName, out var createdNew);
        if (!createdNew)
        {
            MessageBox.Show(
                "BVMN Screen Guard đang chạy.\nKiểm tra biểu tượng ở khay hệ thống.",
                "BVMN Screen Guard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            AppLogger.Error("Program", "Loi khong xu ly duoc tren UI thread", e.Exception);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                AppLogger.Error("Program", "Loi khong xu ly duoc", ex);
            }
        };

        try
        {
            Application.Run(new AppTrayContext());
        }
        catch (Exception ex)
        {
            AppLogger.Error("Program", "Ung dung dung do loi", ex);
            MessageBox.Show(
                "Ứng dụng gặp lỗi và sẽ thoát.\nXem log tại %AppData%\\BVMNScreenGuard\\app.log",
                "BVMN Screen Guard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
