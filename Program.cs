var todos = new List<string>();
var jalan = true;

Console.WriteLine("=== Simple Todo App ===");

while (jalan)
{
    Console.WriteLine("\n1. Tambah todo");
    Console.WriteLine("2. Lihat semua");
    Console.WriteLine("3. Hapus todo");
    Console.WriteLine("4. Keluar");
    Console.Write("Pilihan: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            Console.Write("Masukkan todo: ");
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) { todos.Add(input); Console.WriteLine($"✓ '{input}' ditambahkan!"); }
            break;
        case "2":
            if (todos.Count == 0) Console.WriteLine("Belum ada todo.");
            else for (int i = 0; i < todos.Count; i++) Console.WriteLine($"{i+1}. {todos[i]}");
            break;
        case "3":
            Console.Write("Nomor yang dihapus: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= todos.Count)
                { Console.WriteLine($"✓ '{todos[n-1]}' dihapus!"); todos.RemoveAt(n - 1); }
            else Console.WriteLine("Nomor tidak valid.");
            break;
        case "4": jalan = false; break;
        default: Console.WriteLine("Pilihan tidak dikenal."); break;
    }
}

Console.WriteLine("\nSampai jumpa!");