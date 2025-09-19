



namespace GSTASK.Application.Features.Articles.Queries.Filter;

public record ArticlesFilterRequest(DateTime? after,
                                    DateTime? before,
                                    Guid? userId,
                                    FilterRequest? filters,
                                    string? key,
                                    ArticlesOrderBy? order, 
                                    int page=1 ,
                                    int size=10):IRequest<Result>;
