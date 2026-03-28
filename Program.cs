

using System.Text.Json;
using QCmd.Models;

if (args.Length == 0)
{
    Console.WriteLine("Use: qcmd <command_linux>");
    return;
}

var cmdPwsh = args[0];

using var stream = typeof(Program)
    .Assembly
    .GetManifestResourceStream("QCmd.cmds.json");

using var reader = new StreamReader(stream!);
var cmdJson = reader.ReadToEnd();

var cmdLList = JsonSerializer.Deserialize<List<CmdItem>>(cmdJson);

if (cmdLList?.Count >= 0)
{

    var matchedCmds = cmdLList
        .Where(cmd => (cmd.PowerShell?.Contains(cmdPwsh, StringComparison.OrdinalIgnoreCase) ?? false) ||
                      (cmd.Linux?.Contains(cmdPwsh, StringComparison.OrdinalIgnoreCase) ?? false) ||
                      (cmd.Description?.Contains(cmdPwsh, StringComparison.OrdinalIgnoreCase) ?? false))
        .ToList();

    foreach (var cmdCmd in matchedCmds)
    {
        printCmd("Linux", cmdCmd.Linux);
        printCmd("PowerShell", cmdCmd.PowerShell);
        printCmd("Description", cmdCmd.Description);
        printCmd("Example", cmdCmd.Example);
        Console.WriteLine();
    }

}

void printCmd(string cmdName, string cmdValue)
{
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write($"{cmdName}: ");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(cmdValue);
    Console.ResetColor();
}

