"""Compare an exported C# ledger trace with the expected states. Requires only Python 3."""
import csv
import sys
from pathlib import Path

FIELDS = ('bank', 'street', 'bought', 'delivered', 'ready', 'saved', 'quarter',
          'finale_pending', 'completed_streets')
KEY = ('case_id', 'step')

def read(path):
    result = {}
    with path.open(encoding='utf-8-sig', newline='') as f:
        reader = csv.DictReader(f)
        missing = set(KEY + FIELDS).difference(reader.fieldnames or [])
        if missing:
            raise ValueError(f'{path.name} lacks {sorted(missing)}')
        for row in reader:
            key = (row['case_id'], int(row['step']))
            if key in result:
                raise ValueError(f'Duplicate case and step {key}')
            result[key] = {field: int(row[field]) for field in FIELDS}
    if not result:
        raise ValueError(f'{path.name} contains no states')
    return result

def main():
    if len(sys.argv) != 2:
        raise ValueError('Usage: python CompareGiftTrace.py path/to/ActualGiftStates.csv')
    expected_path = Path(__file__).with_name('GiftEconomyCases.csv')
    actual_path = Path(sys.argv[1])
    if actual_path.resolve() == expected_path.resolve():
        raise ValueError('Export observations from the game into a separate CSV first.')
    want, got = read(expected_path), read(actual_path)
    mismatches = 0
    for key in sorted(want.keys() | got.keys()):
        if key not in want or key not in got:
            print(key, 'unexpected row' if key not in want else 'missing row')
            mismatches += 1
            continue
        issues = [f'{field} expected {value} got {got[key][field]}' for field, value
                  in want[key].items() if got[key][field] != value]
        if issues:
            print(key, ', '.join(issues))
            mismatches += 1
    print(f'{len(want)} expected states, {len(got)} observed states, {mismatches} mismatched rows')
    return 1 if mismatches else 0

if __name__ == '__main__':
    try:
        sys.exit(main())
    except (ValueError, OSError, csv.Error, TypeError) as exc:
        print(exc, file=sys.stderr)
        sys.exit(2)
