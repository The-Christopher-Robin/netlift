import grpc from 'k6/net/grpc';
import { check, sleep } from 'k6';

const GRPC_HOST = __ENV.GRPC_HOST || 'localhost:8080';

const client = new grpc.Client();
client.load(['../../src/CatalogApi/Protos'], 'catalog.proto');
client.load(['../../src/OrderApi/Protos'], 'order.proto');

export const options = {
  stages: [
    { duration: '30s', target: 5 },
    { duration: '1m', target: 20 },
    { duration: '30s', target: 50 },
    { duration: '1m', target: 50 },
    { duration: '30s', target: 0 },
  ],
  thresholds: {
    grpc_req_duration: ['p(99)<500', 'p(95)<200'],
    'grpc_req_duration{rpc_method:GetProduct}': ['p(99)<300'],
    'grpc_req_duration{rpc_method:ListProducts}': ['p(99)<400'],
    'grpc_req_duration{rpc_method:GetOrder}': ['p(99)<300'],
  },
};

export default function () {
  client.connect(GRPC_HOST, { plaintext: true });

  const catalogGetRes = client.invoke('catalog.CatalogGrpc/GetProduct', {
    id: 'prod-001',
  });
  check(catalogGetRes, {
    'GetProduct status OK': (r) => r && r.status === grpc.StatusOK,
    'GetProduct has name': (r) => r && r.message && r.message.name !== '',
  });

  const catalogListRes = client.invoke('catalog.CatalogGrpc/ListProducts', {
    pageSize: 10,
    page: 1,
  });
  check(catalogListRes, {
    'ListProducts status OK': (r) => r && r.status === grpc.StatusOK,
    'ListProducts has products': (r) =>
      r && r.message && r.message.products.length > 0,
  });

  const orderGetRes = client.invoke('order.OrderGrpc/GetOrder', {
    id: 'ord-001',
  });
  check(orderGetRes, {
    'GetOrder status OK': (r) => r && r.status === grpc.StatusOK,
    'GetOrder has status': (r) => r && r.message && r.message.status !== '',
  });

  const orderListRes = client.invoke('order.OrderGrpc/ListOrders', {
    customerId: '',
  });
  check(orderListRes, {
    'ListOrders status OK': (r) => r && r.status === grpc.StatusOK,
  });

  client.close();
  sleep(1);
}
