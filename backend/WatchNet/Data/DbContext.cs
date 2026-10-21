using Microsoft.EntityFrameworkCore;

namespace WatchNet.Data;

public class WatchNetDbContext(DbContextOptions<WatchNetDbContext> options) : DbContext(options)
{

}
