import http from 'k6/http';
import { check, sleep, group } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:8080';

export const options = {
  stages: [
    { duration: '30s', target: 10 },
    { duration: '1m', target: 50 },
    { duration: '30s', target: 100 },
    { duration: '1m', target: 100 },
    { duration: '30s', target: 0 },
  ],
  thresholds: {
    http_req_duration: ['p(99)<500', 'p(95)<200'],
    http_req_failed: ['rate<0.01'],
    'group_duration{group:::Catalog API}': ['p(99)<400'],
    'group_duration{group:::Order API}': ['p(99)<400'],
    'group_duration{group:::Search API}': ['p(99)<300'],
  },
};

export default function () {
  group('Catalog API', function () {
    const listRes = http.get(`${BASE_URL}/api/catalog`);
    check(listRes, {
      'catalog list status 200': (r) => r.status === 200,
      'catalog list has products': (r) => JSON.parse(r.body).length > 0,
    });

    const getRes = http.get(`${BASE_URL}/api/catalog/prod-001`);
    check(getRes, {
      'catalog get status 200': (r) => r.status === 200,
      'catalog get correct id': (r) => JSON.parse(r.body).id === 'prod-001',
    });

    const createPayload = JSON.stringify({
      name: 'Load Test Product',
      description: 'Created during k6 load test',
      price: 9.99,
      category: 'Test',
      stockQuantity: 10,
    });
    const createRes = http.post(`${BASE_URL}/api/catalog`, createPayload, {
      headers: { 'Content-Type': 'application/json' },
    });
    check(createRes, {
      'catalog create status 201': (r) => r.status === 201,
    });
  });

  group('Order API', function () {
    const listRes = http.get(`${BASE_URL}/api/orders`);
    check(listRes, {
      'orders list status 200': (r) => r.status === 200,
    });

    const getRes = http.get(`${BASE_URL}/api/orders/ord-001`);
    check(getRes, {
      'order get status 200': (r) => r.status === 200,
    });
  });

  group('Search API', function () {
    const searchRes = http.get(`${BASE_URL}/api/search?q=mouse`);
    check(searchRes, {
      'search status 200': (r) => r.status === 200,
      'search has results': (r) => JSON.parse(r.body).totalResults > 0,
    });

    const suggestRes = http.get(`${BASE_URL}/api/search/suggest?q=key`);
    check(suggestRes, {
      'suggest status 200': (r) => r.status === 200,
    });
  });

  group('User API', function () {
    const listRes = http.get(`${BASE_URL}/api/users`);
    check(listRes, {
      'users list status 200': (r) => r.status === 200,
    });
  });

  group('Inventory API', function () {
    const listRes = http.get(`${BASE_URL}/api/inventory`);
    check(listRes, {
      'inventory list status 200': (r) => r.status === 200,
    });
  });

  group('Health Checks', function () {
    const healthRes = http.get(`${BASE_URL}/healthz`);
    check(healthRes, {
      'health check status 200': (r) => r.status === 200,
    });
  });

  sleep(1);
}
