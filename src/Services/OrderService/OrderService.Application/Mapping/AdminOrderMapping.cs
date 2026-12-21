using AutoMapper;
using OrderService.Application.Dtos.Order;
using OrderService.Domain.Entities.OrderEntities;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace OrderService.Application.Mapping
{
    public class AdminOrderMapping : Profile
    {
        public AdminOrderMapping(){
            CreateMap<Order, AdminOrderResponseDto>()
                .ForMember(
                dest => dest.OrderId,
                opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Items,
                opt => opt.MapFrom(
                    src => src.OrderItems));

            CreateMap<OrderItem, OrderItemResponseDto>();

            CreateMap<Order, RecentOrderDto>()
                .ForMember(dest => dest.OrderId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserName,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Email,
                    opt => opt.Ignore());
        }
    }
}
