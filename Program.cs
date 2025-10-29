namespace Mid_Term;

class Program
{
    static int[] array = new int[10];
    static BinaryTree tree = new BinaryTree();
    static bool dataEntered = false;
    static bool treeCr = false;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int choice;

        do
        {
            DisplayMenu();
            Console.Write("\nNhập lựa chọn của bạn: ");
            
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("\nLựa chọn không hợp lệ! Vui lòng nhập số từ 1-5.");
                Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
                continue;
            }

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    InputData();
                    break;
                case 2:
                    SortArray();
                    break;
                case 3:
                    CreateTree();
                    break;
                case 4:
                    TraverseTree();
                    break;
                case 5:
                    Console.WriteLine("Kết thúc!");
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ! Vui lòng chọn từ 1-5.");
                    break;
            }

            if (choice != 5)
            {
                Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
            }

        } while (choice != 5);
    }

    static void DisplayMenu()
    {
        Console.Clear();
        Console.WriteLine("1. Nhập dữ liệu (10 phần tử)");
        Console.WriteLine("2. Sắp xếp mảng (tăng dần & giảm dần)");
        Console.WriteLine("3. Tạo cây nhị phân");
        Console.WriteLine("4. Duyệt cây (Preorder, Inorder, Postorder)");
        Console.WriteLine("5. Kết thúc chương trình");
    }

    static void InputData()
    {
        Console.WriteLine("Nhập 10 phần tử cho mảng:");
        Console.WriteLine();

        for (int i = 0; i < 10; i++)
        {
            bool validInput = false;
            while (!validInput)
            {
                Console.Write($"Phần tử [{i}]: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out array[i]))
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Vui lòng nhập một số nguyên hợp lệ!");
                }
            }
        }

        dataEntered = true;
        treeCr = false;
        
        Console.WriteLine("\nĐã nhập thành công 10 phần tử!");
        Console.WriteLine("\nMảng vừa nhập:");
        Console.Write("   ");
        DisplayArray(array);
    }

    static void SortArray()
    {
        if (!dataEntered)
        {
            Console.WriteLine("Chưa có dữ liệu! Vui lòng nhập dữ liệu trước (chọn mục 1).");
            return;
        }
        
        Console.WriteLine("\nMảng ban đầu:");
        Console.Write("   ");
        DisplayArray(array);

        // Sắp xếp tăng dần
        int[] ascArray = (int[])array.Clone();
        Array.Sort(ascArray);

        Console.WriteLine("\n\nMảng sau khi sắp xếp TĂNG DẦN:");
        Console.Write("   ");
        DisplayArray(ascArray);

        // Sắp xếp giảm dần
        int[] descArray = (int[])array.Clone();
        Array.Sort(descArray);
        Array.Reverse(descArray);

        Console.WriteLine("\n\nMảng sau khi sắp xếp GIẢM DẦN:");
        Console.Write("   ");
        DisplayArray(descArray);

        Console.WriteLine("\n\nSắp xếp hoàn tất!");
    }

    // Chức năng 3: Tạo cây nhị phân
    static void CreateTree()
    {
        if (!dataEntered)
        {
            Console.WriteLine("Chưa có dữ liệu! Vui lòng nhập dữ liệu trước (chọn mục 1).");
            return;
        }
        
        // Tạo cây mới
        tree = new BinaryTree();
        
        Console.WriteLine("\nDữ liệu mảng:");
        Console.Write("   ");
        DisplayArray(array);
        
        // Thêm các phần tử vào cây
        foreach (int value in array)
        {
            tree.Insert(value);
        }

        treeCr = true;
        Console.WriteLine("\nĐã tạo cây nhị phân thành công!");
    }

    // Chức năng 4: Duyệt cây
    static void TraverseTree()
    {
        if (!dataEntered)
        {
            Console.WriteLine("Chưa có dữ liệu! Vui lòng nhập dữ liệu trước (chọn mục 1).");
            return;
        }

        if (!treeCr)
        {
            Console.WriteLine("Chưa tạo cây! Vui lòng tạo cây trước (chọn mục 3).");
            return;
        }
        
        Console.WriteLine("\nDữ liệu gốc:");
        Console.Write("   ");
        DisplayArray(array);

        Console.WriteLine("\n\nCác phương thức duyệt cây:\n");

        // Preorder
        Console.WriteLine("PREORDER:");
        Console.Write("   ");
        tree.PreOrder(tree.Root);
        Console.WriteLine();

        // Inorder
        Console.WriteLine("\nINORDER:");
        Console.Write("   ");
        tree.InOrder(tree.Root);
        Console.WriteLine();

        // Postorder
        Console.WriteLine("\nPOSTORDER:");
        Console.Write("   ");
        tree.PostOrder(tree.Root);
        Console.WriteLine();
    }

    // Function show array
    static void DisplayArray(int[] arr)
    {
        Console.Write("[");
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i]);
            if (i < arr.Length - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");
    }
}