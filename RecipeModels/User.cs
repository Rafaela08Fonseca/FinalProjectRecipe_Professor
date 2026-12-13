using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace RecipeModels
{
    public class User //    Representa um usuário do sistema, que pode ser um administrador ou um usuário comum 
    {
        public int Id { get; set; } //  número inteiro que leva o id do usuário
        public string UserName { get; set; } // nome de usuário utilizado para login e identificação do usuário no sistema  
        public string Email { get; set; } // endereço de e-mail do usuário, utilizado para comunicação e recuperação de senha   
        public string Password { get; set; } // senha do usuário, utilizada para autenticação e acesso ao sistema   

        public bool IsAdmin { get; set; } // indica se o usuário é um administrador do sistema (true) ou um usuário comum (false)   
        public List<Comment> Comments { get; set; } // lista de comentários feitos pelo usuário em receitas (associação com a classe Comment)   
        public List<UserFavorites> FavoriteRecipes { get; set; } // lista de receitas favoritas do usuário (associação com a classe UserFavorites, que representa a relação entre usuário e receita)    

        public User() //    construtor padrão
        {
        }

        public User(int id, string username) // construtor com parâmetros
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            UserName = username; // atribui o valor do parâmetro username à propriedade UserName    
        }

        public User(int id, string userName, string email, bool isAdmin) // construtor com parâmetros   
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id    
            UserName = userName; // atribui o valor do parâmetro userName à propriedade UserName    
            Email = email; // atribui o valor do parâmetro email à propriedade Email    
            IsAdmin = isAdmin; // atribui o valor do parâmetro isAdmin à propriedade IsAdmin    
        }

        public User(string name, string email, string password) //  construtor com parâmetros
        {
            UserName = name; // atribui o valor do parâmetro name à propriedade UserName    
            Email = email; // atribui o valor do parâmetro email à propriedade Email    
            Password = password; // atribui o valor do parâmetro password à propriedade Password    
        }

        public User(string username, string email) // construtor com parâmetros 
        {
            UserName = username; // atribui o valor do parâmetro username à propriedade UserName    
            Email = email; // atribui o valor do parâmetro email à propriedade Email    
        }

        public User(int id, List<UserFavorites> favoritesRecipes) // construtor com parâmetros  
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id    
            FavoriteRecipes = favoritesRecipes; // atribui o valor do parâmetro favoritesRecipes à propriedade FavoriteRecipes  
        }
    }
}
