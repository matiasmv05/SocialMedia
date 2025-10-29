using SocialMedia.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        public static string PostQuerySqlServer = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
        public static string PostQueryMySQl = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        LIMIT @Limit
                    ";
        public static string PostComentadosUsuariosActivos = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComentarios
                    FROM Post p
                    JOIN Comment c ON p.Id = c.PostId
                    JOIN User u ON c.UserId = u.Id
                    WHERE u.IsActive = 1        
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComentarios DESC;            
                    ";
        public static string UsersDontComment = @"
SELECT U.FirstName , U.LastName , U.Email
FROM User U
left join Comment C ON C.UserId = U.Id
where(C.Id is null);";

        public static string Comments3MounthsAgo25YearsOld = @" 
select
    C.Id as IdComment,
    C.Description ,
    U.FirstName,
    U.LastName,
    TIMESTAMPDIFF(year, U.DateOfBirth, CURDATE()) as Edad
FROM User U
inner join Comment C ON C.UserId = U.Id
where 
    TIMESTAMPDIFF(YEAR, U.DateOfBirth, CURDATE()) > 25
    and C.Date >= DATE_SUB(CURDATE(), interval 3 month);

";

        public static string CommentsUsersInDiferrentUsersPosts = @"
select
U.FirstName, U.LastName, COUNT(DISTINCT P.UserId) as CantidadUsuariosDiferentes
FROM User U
inner join Comment C ON C.UserId = U.Id
inner join Post P ON C.PostId = P.Id
group by U.Id, U.FirstName, U.LastName
having COUNT(DISTINCT P.UserId) >= 3;
";

        public static string CommentsPostsUsersYoung = @"
        SELECT
    P.Id , P.Description , COUNT(C.Id) as TotalComentarios
from Post P
inner join Comment C on C.PostId = P.Id
inner join User U on C.UserId = U.Id
where TIMESTAMPDIFF(YEAR, U.DateOfBirth, CURDATE()) < 18
group by P.Id, P.Description
having COUNT(C.Id) > 0;
";


        public static string DensidadComentariosPorDia = @"
select
DAYNAME(C.Date) AS DiaSemana,
COUNT(C.Id) AS TotalComentarios,
COUNT(DISTINCT C.UserId) AS UsuariosUnicos
from Comment C
where C.Date is not null
group by DAYNAME(C.Date)
order by DAYOFWEEK(C.Date) asc;
";

    }
}
