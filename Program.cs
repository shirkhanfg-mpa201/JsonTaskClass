
using JsonTask2;
using Newtonsoft.Json;

bool inMain = true;
while (inMain)
{
    Console.WriteLine("1) Users");
    Console.WriteLine("2) Posts");
    Console.WriteLine("3) Cixis edin");
    Console.Write("Secim edin: ");
    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            bool inUserMenu = true;
            while (inUserMenu)
            {
                Console.WriteLine();
                Console.WriteLine("User menu");
                Console.WriteLine("1.Create User");
                Console.WriteLine("2.Show All Users");
                Console.WriteLine("3.Update User");
                Console.WriteLine("4.Delete User");
                Console.WriteLine("5.User menudan cixis edin");
                Console.Write("Secim edin: ");
                var choiceUser = Console.ReadLine();
                switch (choiceUser)
                {
                    case "1":
                        CreateUser();
                        break;
                    case "2":
                        ShowUsers();
                        break;
                    case "3":
                        UpdateUser();
                        break;
                    case "4":
                        DeleteUser();
                        break;
                    case "5":
                        inUserMenu = false;
                        Console.WriteLine();
                        break;
                    default:
                        Console.WriteLine("Yanlis secim");
                        Console.WriteLine();
                        break;
                }

            }
            break;
        case "2":
            bool inPostMenu = true;
            while (inPostMenu)
            {
                Console.WriteLine();
                Console.WriteLine("Post menu");
                Console.WriteLine("1) Create Post");
                Console.WriteLine("2) Show All Posts");
                Console.WriteLine("3) Update Post");
                Console.WriteLine("4) Delete Post");
                Console.WriteLine("5) Post menudan cixis edin");
                Console.Write("Secim edin: ");
                var choicePost = Console.ReadLine();
                switch (choicePost)
                {
                    case "1":
                        CreatePost();
                        break;
                    case "2":
                        ShowPosts();
                        break;
                    case "3":
                        break;
                    case "4":
                        break;
                    case "5":
                        inPostMenu = false;
                        Console.WriteLine();
                        break;
                    default:
                        Console.WriteLine("Yanlis secim");
                        Console.WriteLine();
                        break;
                }

            }
            break;
        case "3":
            inMain = false;
            break;
        default:
            Console.WriteLine("Yanlis secim");
            Console.WriteLine();
            break;
    }
}

static void ShowUsers()
{
    List<User> users = new List<User>();
    using (StreamReader sr = new StreamReader("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        users = JsonConvert.DeserializeObject<List<User>>(sr.ReadToEnd());
        
    }
    foreach (var item in users)
    {
        item.ShowInfo();
        Console.WriteLine("--------------");
    }

}

static void CreateUser()
{
    List<User> users = new List<User>();
    using (StreamReader sr = new StreamReader("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        users = JsonConvert.DeserializeObject<List<User>>(sr.ReadToEnd());
    }

    Console.Write("Id daxil edin: ");
    int userId;
    while(!int.TryParse(Console.ReadLine(), out userId))
    {
        Console.WriteLine("Duzgun ID daxil edin:");
    }
    foreach (var item in users)
    {
        if (item.Id == userId)
        {
            Console.WriteLine("Bu id movcuddur");
            Console.WriteLine();
            return;
        }
    }
    Console.Write("Name daxil edin: ");
    var userName = Console.ReadLine();
    Console.Write("Username daxil edin: ");
    var userUsername = Console.ReadLine();
    Console.Write("Email daxil edin: ");
    var userEmail = Console.ReadLine();
    Console.Write("Phone daxil edin: ");
    var userPhone = Console.ReadLine();
    Console.Write("Website daxil edin: ");
    var userWebsite = Console.ReadLine();

    User newUser = new User(userId, userName, userUsername, userEmail, userPhone, userWebsite);
    users.Add(newUser);
    var json = JsonConvert.SerializeObject(users);
    using (StreamWriter sw = new StreamWriter("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        sw.WriteLine(json);
    }

}

static void UpdateUser()
{
    List<User> users = new List<User>();
    using (StreamReader sr = new StreamReader("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        users = JsonConvert.DeserializeObject<List<User>>(sr.ReadToEnd());
    }

    Console.WriteLine("ID daxil edin");
    int userId;
    while(!int.TryParse(Console.ReadLine(), out userId))
    {
        Console.WriteLine("Duzgun ID daxil edin:");
    }
    User updateUser = users.FirstOrDefault(u => u.Id == userId && u.IsDeleted == false);
    while (updateUser == null)
    {
        Console.WriteLine("Bele bir user tapilmadi, yeniden cehd edin");
        userId = Convert.ToInt32(Console.ReadLine());
        updateUser = users.FirstOrDefault(u => u.Id == userId && u.IsDeleted == false);
    }
    Console.WriteLine("Yeni ad daxil edin");
    string uptatedName = Console.ReadLine();
    Console.WriteLine("Yeni username daxil edin");
    string uptatedUsername = Console.ReadLine();
    Console.WriteLine("Yeni email daxil edin");
    string uptatedEmail = Console.ReadLine();
    Console.WriteLine("Yeni phone daxil edin");
    string uptatedPhone = Console.ReadLine();
    Console.WriteLine("Yeni website daxil edin");
    string uptatedWebsite = Console.ReadLine();
    updateUser.Name = uptatedName;
    updateUser.UserName = uptatedUsername;
    updateUser.Email = uptatedEmail;
    updateUser.Phone = uptatedPhone;
    updateUser.Website = uptatedWebsite;

    var json = JsonConvert.SerializeObject(users);
    using (StreamWriter sw = new StreamWriter("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        sw.WriteLine(json);
        
    }
    

}


static void DeleteUser()
{
    List<User> users = new List<User>();
    using (StreamReader sr = new StreamReader("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        users = JsonConvert.DeserializeObject<List<User>>(sr.ReadToEnd());
    }
    Console.WriteLine("ID daxil edin");
    int userId;
    while(!int.TryParse(Console.ReadLine(), out userId))
    {
        Console.WriteLine("Duzgun ID daxil edin:");
    }
    User deleteUser = users.FirstOrDefault(u => u.Id == userId && u.IsDeleted == false);
    while (deleteUser == null)
    {
        Console.WriteLine("Bele bir user tapilmadi, yeniden cehd edin");
        userId = Convert.ToInt32(Console.ReadLine());
        deleteUser = users.FirstOrDefault(u => u.Id == userId && u.IsDeleted == false);
    }
    deleteUser.IsDeleted = true;
    var json = JsonConvert.SerializeObject(users);
    using (StreamWriter sw = new StreamWriter("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\user.json"))
    {
        sw.WriteLine(json);
    }
}


static void ShowPosts()
{
    List<Post> posts = new List<Post>();
    using (StreamReader sr = new StreamReader("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\post.json"))
    {
        posts = JsonConvert.DeserializeObject<List<Post>>(sr.ReadToEnd());
    }


    foreach (var item in posts)
    {
        item.ShowInfo();
        Console.WriteLine("--------------");
    }
}

static void CreatePost()
{
    List<Post> posts = new List<Post>();
    using (StreamReader sr = new StreamReader("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\post.json"))
    {
        posts = JsonConvert.DeserializeObject<List<Post>>(sr.ReadToEnd());
    }

    Console.Write("Id daxil edin: ");
    int postId;
    while (!int.TryParse(Console.ReadLine(), out postId))
    {
        Console.WriteLine("Duzgun ID daxil edin:");
    }

    foreach (var item in posts)
    {
        if (item.Id == postId)
        {
            Console.WriteLine("Bu id movcuddur");
            Console.WriteLine();
            return;
        }
    }

    Console.Write("User ID daxil edin: ");
    int userId;
    while (!int.TryParse(Console.ReadLine(), out userId))
    {
        Console.WriteLine("Duzgun User ID daxil edin:");
    }

    Console.Write("Title daxil edin: ");
    var postTitle = Console.ReadLine();

    Console.Write("Body daxil edin: ");
    var postBody = Console.ReadLine();

    Post newPost = new Post(userId, postId, postTitle, postBody);
    posts.Add(newPost);

    var json = JsonConvert.SerializeObject(posts);
    using (StreamWriter sw = new StreamWriter("C:\\Users\\User\\source\\repos\\JsonTask2\\JsonTask2\\post.json"))
    {
        sw.WriteLine(json);
    }

    Console.WriteLine("Post ugurla yaradildi!");
}


