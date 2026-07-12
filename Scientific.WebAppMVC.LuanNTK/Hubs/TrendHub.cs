using Microsoft.AspNetCore.SignalR;

namespace Scientific.WebAppMVC.LuanNTK.Hubs
{
    /// <summary>
    /// Hub realtime cho module Trend. Client kết nối tới "/hubs/trend" để
    /// nhận thông báo mỗi khi TrendRecord được tạo/sửa/xóa, và tự cập nhật
    /// bảng danh sách mà không cần load lại trang.
    /// </summary>
    public class TrendHub : Hub
    {
    }
}
