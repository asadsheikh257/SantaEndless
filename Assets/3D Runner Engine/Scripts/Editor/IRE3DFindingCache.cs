using System;
using System.Linq;
using UnityEditor;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // One index per report; filtering is rebuilt only when the filter or report changes.
    internal sealed class IRE3DFindingCache
    {
        private IRE3DDiagnosticReport report;
        private string[] text;
        private IRE3DFinding[] rows = Array.Empty<IRE3DFinding>();
        private string search;
        private int severity = -1;
        private Object resource;
        internal int Errors, Warnings, Rebuilds;
        internal void Clear() { report = null; text = null; rows = Array.Empty<IRE3DFinding>(); search = null; severity = -1; resource = null; }
        internal IRE3DFinding[] Get(IRE3DDiagnosticReport source, string query, int level, Object filter)
        {
            if (report != source)
            {
                report = source;
                text = source.Findings.Select(f => f.Message + " " + f.Property + " " + f.Location).ToArray();
                Errors = source.Findings.Count(f => f.Severity == MessageType.Error);
                Warnings = source.Findings.Count(f => f.Severity == MessageType.Warning);
                severity = -1;
            }
            if (search == query && severity == level && resource == filter) return rows;
            search = query; severity = level; resource = filter; Rebuilds++;
            rows = source.Findings.Where((f, i) => (level == 0 || f.Severity == (level == 1 ? MessageType.Error : level == 2 ? MessageType.Warning : MessageType.Info)) &&
                (!filter || f.Resource == filter) && text[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
            return rows;
        }
    }
}
