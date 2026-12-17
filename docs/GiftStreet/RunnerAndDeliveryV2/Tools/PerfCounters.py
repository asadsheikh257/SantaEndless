from pathlib import Path
import csv,json,numpy as np
d=Path('docs/GiftStreet/RunnerAndDeliveryV2/Performance');out=[]
for version in ['Before','After']:
 for speed in ['7','12.5','18']:
  rows=list(csv.DictReader((d/f'{version}-{speed}.csv').open()))
  def metric(field,scale=1,positive=False):
   a=np.array([float(r[field])*scale for r in rows]);valid=a[a>0]if positive else a[a>=0]
   return dict(valid_samples=len(valid),total_samples=len(a),mean=float(valid.mean()),p50=float(np.percentile(valid,50)),p95=float(np.percentile(valid,95)),p99=float(np.percentile(valid,99)),worst=float(valid.max()))if len(valid)else dict(valid_samples=0,total_samples=len(a),status='unavailable')
  out.append(dict(version=version,speed=speed,main_thread_recorder_ms=metric('mainNs',1e-6),render_thread_recorder_ms=metric('renderNs',1e-6),gpu_positive_native_ms=metric('gpuMs',positive=True),setpass=metric('setpass'),vertices=metric('vertices'),batches='Unavailable: recorder handle was valid but all samples were zero; no zero-cost claim'))
(d/'COUNTER_SUMMARY.json').write_text(json.dumps(dict(rows=out,note='Main Thread / Render Thread ProfilerRecorder samples, not isolated script-active CPU time; main may include waits. Positive FrameTimingManager GPU observations retained with valid/total counts, zero/unavailable excluded. Timed source CSV and original summaries remain authoritative.'),indent=2)+'\n')
print(json.dumps([dict(version=r['version'],speed=r['speed'],main_mean=r['main_thread_recorder_ms'].get('mean'),gpu_positive=r['gpu_positive_native_ms']['valid_samples'],setpass_mean=r['setpass']['mean'])for r in out],indent=2))
