using Common.Query;
using Dapper;
using Shop.Domain.SellerAgg;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category;
using Shop.Query.Category.DTOs;
using Shop.Query.Product.DTOs;

namespace Shop.Query.Product.GetProductForShop
{
    public class GetProductForShopQueryHandler : IBaseQueryHandler<GetProductForShopQuery, ProductShopResult>
    {

        private readonly DapperContext _dapperContext;
        private readonly ShopContext _context;

        public GetProductForShopQueryHandler(DapperContext dapperContext, ShopContext context)
        {
            _dapperContext = dapperContext;
            _context = context;
        }

        public async Task<ProductShopResult> Handle(GetProductForShopQuery request, CancellationToken cancellationToken)
        {
            var @params = request.Filterparam;
            string conditions = "";
            string orderBy = "";
            string inventoryOrderBy = "i.Price Asc";
            CetegoryDTO? selectedCategory = null;
            if (!string.IsNullOrWhiteSpace(@params.CategorySlug))
            {
                var category =  _context.Categories.FirstOrDefault(f => f.Slug == @params.CategorySlug);

                if (category != null)
                {
                    conditions += @$" and (A.CategoryId={category.Id} or A.SubCategoryId={category.Id}
                              or A.SUBSubCategoryId={category.Id})";
                    selectedCategory = category.Map();
                }
            }

            if (!string.IsNullOrWhiteSpace(@params.Search))
            {
                conditions += $" and A.Title Like N'%{@params.Search}%'";
            }

            if (@params.OnlyAvailableProducts)
            {
                conditions += " and A.Count>=1";
            }

            if (@params.JustHasDiscount)
            {
                conditions += " and A.DiscountPercent>0";
                inventoryOrderBy = "i.DiscountPercent Desc";
            }
            switch (@params.SearchOrderBy)
            {
                case ProductSearchOrderBy.Cheapest:
                    {
                        orderBy = "A.Price Asc";
                        break;
                    }
                case ProductSearchOrderBy.Expensive:
                    {
                        orderBy = "A.Price Desc";
                        break;
                    }
                case ProductSearchOrderBy.Latest:
                    {
                        orderBy = "A.Id Desc";
                        break;
                    }
                default:
                    orderBy = "p.Id";
                    break;
            }
            using var sqlConnection = _dapperContext.CreateConnetction();

            var skip = (@params.PageId - 1) * @params.Take;
            var sql = @$"SELECT Count(A.Title)
            FROM (Select p.Title , i.Price  , i.Id as InventoryId , i.DiscountPercent , i.Count,
                        p.CategoryId,p.SubCategoryId,p.SUBSubCategoryId, p.Id as Id , s.Status
                            ,ROW_NUMBER() OVER(PARTITION BY p.Id ORDER BY {inventoryOrderBy} ) AS RN
            From {_dapperContext.products} p
            left join {_dapperContext.Inventories} i on p.Id=i.ProductId
            left join {_dapperContext.sellers} s on i.SellerId=s.Id)A
            WHERE  A.RN = 1 and A.Status=@status  {conditions}";


            var resultSql = @$"SELECT A.Slug,A.Id ,A.Title,A.Price,A.InventoryId,A.DiscountPercent,A.ImageName
            FROM (Select p.Title , i.Price  , i.Id as InventoryId , i.DiscountPercent,p.ImageName , i.Count,
                        p.CategoryId,p.SubCategoryId,p.SUBSubCategoryId, p.Slug , p.Id as Id , s.Status
                            ,ROW_NUMBER() OVER(PARTITION BY p.Id ORDER BY {inventoryOrderBy}) AS RN
            From {_dapperContext.products} p
            left join {_dapperContext.Inventories} i on p.Id=i.ProductId
            left join {_dapperContext.sellers} s on i.SellerId=s.Id)A
            WHERE  A.RN = 1 and A.Status=@status  {conditions} order By {orderBy} offset @skip ROWS FETCH NEXT @take ROWS ONLY";

            var count =  sqlConnection.QueryFirst<int>(sql, new { status = SellerStatus.Acceped });
            var result = sqlConnection.Query<ProductShopDto>(resultSql,
                new { skip, take = @params.Take, status = SellerStatus.Acceped });
            var model = new ProductShopResult()
            {
                FilterParam = @params,
                Data = result.ToList(),
                CategoryDto = selectedCategory
            };
            model.GeneratePaging(count, @params.Take, @params.PageId);
            return model;
        }
    }
    
}
