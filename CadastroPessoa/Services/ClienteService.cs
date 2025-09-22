using CadastroPessoa.Models;

namespace CadastroPessoa.Services
{
    public class ClienteService
    {
        private List<Cliente> clientes = new();
        private int contador = 1;

        public List<Cliente> Listar() => clientes;
        public void Adicionar (Cliente cliente)
        {
            cliente.Id = contador++;
            clientes.Add(cliente);
        }
        public void Remover(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente != null) 
                clientes.Remove(cliente);
        }
    }
}
