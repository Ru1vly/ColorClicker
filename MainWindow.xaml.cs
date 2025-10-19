using System;
using System.Windows; // OS
using System.Drawing; // Color, Bitmap, Graphics
using System.Windows.Forms; // Screen height and width
using MessageBox = System.Windows.MessageBox; // Use message box of wpf (not forms)
using System.Runtime.InteropServices; // User32.dll (and dll import)

namespace ColorBot
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml.
    /// This class contains the logic for a bot that finds a pixel with a specific hex color on the screen and double-clicks it.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const UInt32 MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const UInt32 MOUSEEVENTF_LEFTUP = 0x0004;

        /// <summary>
        /// Synthesizes mouse motion and button clicks.
        /// </summary>
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, uint dwExtraInf);

        /// <summary>
        /// Moves the cursor to the specified screen coordinates.
        /// </summary>
        /// <param name="x">The new x-coordinate of the cursor.</param>
        /// <param name="y">The new y-coordinate of the cursor.</param>
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Performs a single left mouse click.
        /// </summary>
        private void Click()
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        }

        /// <summary>
        /// Handles the click event of the search pixel button.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="i">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void OnButtonSearchPixelClick(object sender, RoutedEventArgs i)
        {
            string inputHexColorCode = TextBoxHexColor.Text;
            SearchPixel(inputHexColorCode);
        }

        /// <summary>
        /// Sets the cursor position and performs a double click.
        /// </summary>
        /// <param name="posX">The x-coordinate to move the cursor to.</param>
        /// <param name="posY">The y-coordinate to move the cursor to.</param>
        private void DoubleClickAtPosition(int posX, int posY)
        {
            SetCursorPos(posX, posY);
            Click();
            System.Threading.Thread.Sleep(200);
            Click();
        }

        /// <summary>
        /// Searches the entire screen for a pixel matching the specified hex color code.
        /// </summary>
        /// <param name="hexcode">The hex color code to search for (e.g., "#FF0000" for red).</param>
        /// <returns><c>true</c> if a matching pixel is found and clicked; otherwise, <c>false</c>.</returns>
        private bool SearchPixel(string hexcode)
        {
            // Create a bitmap with the size of the virtual screen.
            Bitmap bitmap = new Bitmap(SystemInformation.VirtualScreen.Width, SystemInformation.VirtualScreen.Height);

            // Create a graphics object from the bitmap to capture the screen.
            Graphics graphics = Graphics.FromImage(bitmap as Image);

            // Copy the screen content to the graphics object.
            graphics.CopyFromScreen(0, 0, 0, 0, bitmap.Size);

            // Translate the user-provided hex code to a Color object.
            Color desiredPixelColor = ColorTranslator.FromHtml(hexcode);

            // Iterate through each pixel on the screen to find a match.
            for (int x = 0; x < SystemInformation.VirtualScreen.Width; x++)
            {
                for (int y = 0; y < SystemInformation.VirtualScreen.Height; y++)
                {
                    // Get the color of the current pixel.
                    Color currentPixelColor = bitmap.GetPixel(x, y);

                    // If the current pixel's color matches the desired color, perform a double click.
                    if (desiredPixelColor == currentPixelColor)
                    {
                        MessageBox.Show(String.Format("Found Pixel at {0}, {1} - Now set mouse cursor", x, y));
                        DoubleClickAtPosition(x, y);
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
