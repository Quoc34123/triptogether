# Frontend

Angular 22, TypeScript 6, standalone components, Router, Signals, RxJS, Angular Material, CDK và SCSS.

Từ thư mục frontend, cài đúng Node 24.15+ (khuyến nghị 24.24.0), sau đó:

```bash
npm ci
npm start
npm run build
npm run test:ci
```

Web dev tại http://localhost:4200. Proxy /api và /hubs tới API local ở cổng 5080. Giao diện Sprint 1 chỉ hiển thị health API và PostgreSQL, chưa có tính năng nghiệp vụ.
