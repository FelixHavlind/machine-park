using MachinePark.Shared;

namespace MachinePark.Client.Services;

public class MachineService
{
    public List<Machine> GetAllMachine()
    {
        return
        [
            new Machine(Guid.NewGuid(), "Machine #1", true, "Last Data", DateTime.Now),
            new Machine(Guid.NewGuid(), "Machine #2", false, "Last Data", DateTime.Now),
            new Machine(Guid.NewGuid(), "Machine #3", false, "Last Data", DateTime.Now),
            new Machine(Guid.NewGuid(), "Machine #4", true, "Last Data", DateTime.Now),
        ];
    }
}