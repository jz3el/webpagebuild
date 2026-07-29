import { Order } from './order.model';

export interface Dashboard {
  totalSales: number;
  totalRevenue: number;
  totalProducts: number;
  totalUsers: number;
  totalOrders: number;
  monthlySales: MonthlySales[];
  topProducts: TopProduct[];
  recentOrders: Order[];
  lowStockProducts: LowStockProduct[];
}

export interface MonthlySales {
  month: string;
  orders: number;
  revenue: number;
}

export interface TopProduct {
  productId: number;
  productName: string;
  imageUrl: string;
  unitsSold: number;
  revenue: number;
}

export interface LowStockProduct {
  id: number;
  name: string;
  price: number;
  imageUrl: string;
  categoryName: string;
  brandName: string;
}
