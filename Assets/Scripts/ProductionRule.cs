using System.Collections.Generic;

// representa uma regra de produção do L-System no formato "Predecessor -> Sucessor" (ex: d3 -> d2 M)
public class ProductionRule
{   
    // identificador do símbolo cabeça da produção (ex: "d", "n", "M").
    public string PredecessorId { get; set; }

    public int? PredecessorParam { get; set; } // null se aplicar a qualquer valor ou sem parâmetro

    // sequência ordenada de símbolos que substituem o predecessor quando a regra é aplicada
    public List<Symbol> Successor { get; set; }

    // inicializa uma nova regra de produção com o respetivo predecessor, condição paramétrica e lista sucessora
    public ProductionRule (string predecessorId, int? predecessorParam, List<Symbol> successor)
    {
        PredecessorId = predecessorId;
        PredecessorParam = predecessorParam;
        Successor = successor;
    }

    // avalia se esta produção é aplicável a um determinado símbolo da palavra atual
    public bool Matches(Symbol symbol)
    {   
        // verifica primeiro se o identificador base do símbolo corresponde à cabeça da regra
        if (symbol.Id != PredecessorId) return false;

        // se a regra especificar um parâmetro obrigatório (ex: d3), exige igualdade exata
        if (PredecessorParam.HasValue && symbol.Parameter != PredecessorParam.Value) return false;
        
        return true;
    }
}
