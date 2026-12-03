import { useEffect, useState } from 'react';

// TypeScript interface: exact dezelfde vorm als jouw C# BodyMetric model!
interface BodyMetric {
  id: number;
  date: string;
  weightKg: number;
  calfRestCm: number;
  calfPumpCm: number;
  armPumpCm: number;
  chestCm: number;
}

const API_URL = 'http://localhost:5032/api/metrics';
const GOALS = { weight: 90.0, calf: 40.0, arm: 42.0, chest: 110.0 };
const STARTS = { weight: 77.0, calf: 35.0, arm: 38.0, chest: 98.0 };

function calcPct(current: number, start: number, goal: number): number {
  return Math.min(100, Math.max(0, Math.round(((current - start) / (goal - start)) * 100)));
}

export default function App() {
  const [metrics, setMetrics] = useState<BodyMetric[]>([]);
  const [weightKg, setWeightKg] = useState(83.0);
  const [calfRestCm, setCalfRestCm] = useState(36.0);
  const [calfPumpCm, setCalfPumpCm] = useState(37.5);
  const [armPumpCm, setArmPumpCm] = useState(40.5);
  const [chestCm, setChestCm] = useState(104.0);
  const [error, setError] = useState('');

  async function loadMetrics() {
    const res = await fetch(API_URL);
    const data: BodyMetric[] = await res.json();
    setMetrics(data);
    if (data[0]) {
      setWeightKg(data[0].weightKg);
      setCalfRestCm(data[0].calfRestCm);
      setCalfPumpCm(data[0].calfPumpCm);
      setArmPumpCm(data[0].armPumpCm);
      setChestCm(data[0].chestCm);
    }
  }

  useEffect(() => {
    loadMetrics();
  }, []);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError('');

    const res = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ weightKg, calfRestCm, calfPumpCm, armPumpCm, chestCm }),
    });

    if (!res.ok) {
      setError(await res.text());
      return;
    }
    loadMetrics();
  }

  async function handleDelete(id: number) {
    await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
    loadMetrics();
  }

  const latest = metrics[0];
  const cards = latest
    ? [
        { title: 'Lichaamsgewicht', val: `${latest.weightKg} kg`, goal: `${GOALS.weight} kg`, pct: calcPct(latest.weightKg, STARTS.weight, GOALS.weight) },
        { title: 'Kuit (Pomp / Rust)', val: `${latest.calfPumpCm} / ${latest.calfRestCm} cm`, goal: `${GOALS.calf} cm`, pct: calcPct(latest.calfPumpCm, STARTS.calf, GOALS.calf) },
        { title: 'Arm (Pomp)', val: `${latest.armPumpCm} cm`, goal: `${GOALS.arm} cm`, pct: calcPct(latest.armPumpCm, STARTS.arm, GOALS.arm) },
        { title: 'Borst (Chest)', val: `${latest.chestCm} cm`, goal: `${GOALS.chest} cm`, pct: calcPct(latest.chestCm, STARTS.chest, GOALS.chest) },
      ]
    : [];

  return (
    <div className="bg-zinc-950 text-zinc-100 min-h-screen font-sans p-6">
      <div className="max-w-5xl mx-auto space-y-8">
        <header className="flex flex-col sm:flex-row sm:items-center sm:justify-between border-b border-zinc-800 pb-5">
          <div>
            <span className="text-xs uppercase tracking-widest text-emerald-400 font-semibold">197 cm (6'6") Lean Bulk</span>
            <h1 className="text-3xl font-bold tracking-tight mt-1">TITAN TRACKER</h1>
          </div>
          <p className="text-sm text-zinc-400 mt-2 sm:mt-0">React + TypeScript → .NET 10 API</p>
        </header>

        <section className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          {cards.map((c) => (
            <div key={c.title} className="bg-zinc-900 border border-zinc-800 rounded-2xl p-5">
              <p className="text-xs text-zinc-400">{c.title}</p>
              <div className="flex items-baseline justify-between mt-2">
                <span className="text-xl font-bold">{c.val}</span>
                <span className="text-xs text-emerald-400">Doel: {c.goal}</span>
              </div>
              <div className="w-full bg-zinc-800 h-2 rounded-full mt-4 overflow-hidden">
                <div className="bg-emerald-500 h-full rounded-full transition-all" style={{ width: `${c.pct}%` }} />
              </div>
            </div>
          ))}
        </section>

        <section className="bg-zinc-900 border border-zinc-800 rounded-2xl p-6">
          <h2 className="text-lg font-semibold mb-4">Nieuwe meting loggen</h2>
          <form onSubmit={handleSubmit} className="grid grid-cols-2 md:grid-cols-6 gap-3">
            <div>
              <label className="block text-xs text-zinc-400 mb-1">Gewicht (kg)</label>
              <input type="number" step="0.1" value={weightKg} onChange={(e) => setWeightKg(Number(e.target.value))} required className="w-full bg-zinc-950 border border-zinc-700 rounded-lg px-3 py-2 text-sm" />
            </div>
            <div>
              <label className="block text-xs text-zinc-400 mb-1">Kuit rust (cm)</label>
              <input type="number" step="0.1" value={calfRestCm} onChange={(e) => setCalfRestCm(Number(e.target.value))} required className="w-full bg-zinc-950 border border-zinc-700 rounded-lg px-3 py-2 text-sm" />
            </div>
            <div>
              <label className="block text-xs text-zinc-400 mb-1">Kuit pomp (cm)</label>
              <input type="number" step="0.1" value={calfPumpCm} onChange={(e) => setCalfPumpCm(Number(e.target.value))} required className="w-full bg-zinc-950 border border-zinc-700 rounded-lg px-3 py-2 text-sm" />
            </div>
            <div>
              <label className="block text-xs text-zinc-400 mb-1">Arm pomp (cm)</label>
              <input type="number" step="0.1" value={armPumpCm} onChange={(e) => setArmPumpCm(Number(e.target.value))} required className="w-full bg-zinc-950 border border-zinc-700 rounded-lg px-3 py-2 text-sm" />
            </div>
            <div>
              <label className="block text-xs text-zinc-400 mb-1">Borst (cm)</label>
              <input type="number" step="0.1" value={chestCm} onChange={(e) => setChestCm(Number(e.target.value))} required className="w-full bg-zinc-950 border border-zinc-700 rounded-lg px-3 py-2 text-sm" />
            </div>
            <div className="flex items-end">
              <button type="submit" className="w-full bg-emerald-500 hover:bg-emerald-400 text-zinc-950 font-semibold rounded-lg py-2 px-4 text-sm transition">
                Opslaan
              </button>
            </div>
          </form>
          {error && <p className="text-red-400 text-xs mt-3">{error}</p>}
        </section>

        <section className="bg-zinc-900 border border-zinc-800 rounded-2xl p-6">
          <h2 className="text-lg font-semibold mb-4">Metingen historiek (SQLite)</h2>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="text-xs text-zinc-400 border-b border-zinc-800">
                <tr>
                  <th className="pb-2">Datum</th>
                  <th className="pb-2">Gewicht</th>
                  <th className="pb-2">Kuit rust</th>
                  <th className="pb-2">Kuit pomp</th>
                  <th className="pb-2">Arm pomp</th>
                  <th className="pb-2">Borst</th>
                  <th className="pb-2 text-right">Actie</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-zinc-800">
                {metrics.map((m) => (
                  <tr key={m.id}>
                    <td className="py-3 text-zinc-400">{new Date(m.date).toLocaleDateString('nl-BE')}</td>
                    <td className="py-3 font-medium">{m.weightKg} kg</td>
                    <td className="py-3">{m.calfRestCm} cm</td>
                    <td className="py-3">{m.calfPumpCm} cm</td>
                    <td className="py-3">{m.armPumpCm} cm</td>
                    <td className="py-3">{m.chestCm} cm</td>
                    <td className="py-3 text-right">
                      <button onClick={() => handleDelete(m.id)} className="text-xs text-zinc-500 hover:text-red-400">Verwijder</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      </div>
    </div>
  );
}