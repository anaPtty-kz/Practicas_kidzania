import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  vus: 5,
  duration: '30s',
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500']
  }
};

const baseUrl = __ENV.BASE_URL || 'https://localhost:7071';
const apiKey = __ENV.API_KEY || 'workshop-day2-key';

export default function () {
  const payload = JSON.stringify({
    title: `incident-${__VU}-${__ITER}`,
    description: 'Smoke test incident creation',
    severity: 3
  });

  const params = {
    headers: {
      'Content-Type': 'application/json',
      'X-Api-Key': apiKey
    }
  };

  const res = http.post(`${baseUrl}/api/incidents`, payload, params);

  check(res, {
    'status is 201': (r) => r.status === 201,
    'response time < 500ms': (r) => r.timings.duration < 500
  });

  sleep(1);
}
