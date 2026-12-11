using System.Reflection;

var assembly = Assembly.GetExecutingAssembly();
var version = assembly.GetName().Version;



System.Console.WriteLine("---------------------------------------");
System.Console.WriteLine("-                                     -");
System.Console.WriteLine("-                                     -");
System.Console.WriteLine("-                                     -");
System.Console.WriteLine("-                                     -");
System.Console.WriteLine("---------------------------------------");
System.Console.WriteLine();
System.Console.WriteLine($"Version: {version}");
System.Console.WriteLine($"Plataforma: {Environment.OSVersion}");
System.Console.WriteLine($".NET Version: {Environment.Version}");
System.Console.WriteLine();
System.Console.WriteLine("Estructura del proyecto:");
System.Console.WriteLine("Configuracion .csproj");
System.Console.WriteLine("Carpeta src/ creada");
System.Console.WriteLine("Metadatos configurados");
System.Console.WriteLine();
System.Console.WriteLine("Proximo paso: Agregar argumentos CLI y configuracion del repositorio en Github");
