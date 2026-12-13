using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeModels
{
    public class Recipe // Representa uma receita criada por um usuário 
    {
        public int Id { get; set; } //  número inteiro que leva o id da receita
        public string Name { get; set; } // nome da receita criada pelo usuário 
        public string PreparationMethod { get; set; } //    método de preparo da receita criada pelo usuário (pode ser uma descrição detalhada do passo a passo para preparar a receita)
        public string PreparationTime { get; set; } // tempo de preparo da receita criada pelo usuário (pode ser uma string que indica o tempo estimado para preparar a receita, como "30 minutos" ou "1 hora") 

        public User User { get; set; } // referência ao usuário que criou a receita (associação com a classe User)  
        public Difficulty Difficulty { get; set; } // referência à dificuldade da receita (associação com a classe Difficulty)  
        public Category Category { get; set; } // referência à categoria da receita (associação com a classe Category)  
        public double Rating { get; set; } // valor da avaliação média da receita (pode ser calculado com base nas avaliações feitas pelos usuários)    
        public bool Approved { get; set; } // indica se a receita foi aprovada ou não (pode ser um valor booleano que indica se a receita passou por uma avaliação de qualidade ou não) 

        public List<Comment> Comments { get; set; } //  lista de comentários feitos pelos usuários na receita (associação com a classe Comment)
        public List<RecipeIngredients> RecipeIngredients { get; set; } // lista de ingredientes utilizados na receita (associação com a classe RecipeIngredients, que representa a relação entre receita e ingrediente) 

        public Recipe() { } // construtor padrão    

        public Recipe( // construtor com parâmetros
            int id, // número inteiro que leva o id da receita
            string name, // nome da receita criada pelo usuário
            string preparationMethod, // método de preparo da receita criada pelo usuário (pode ser uma descrição detalhada do passo a passo para preparar a receita)   
            string preparationTime, // tempo de preparo da receita criada pelo usuário (pode ser uma string que indica o tempo estimado para preparar a receita, como "30 minutos" ou "1 hora") 
            User user, //   referência ao usuário que criou a receita (associação com a classe User)
            Difficulty difficulty, // referência à dificuldade da receita (associação com a classe Difficulty)  
            Category category, // referência à categoria da receita (associação com a classe Category)  
            bool approved, // indica se a receita foi aprovada ou não (pode ser um valor booleano que indica se a receita passou por uma avaliação de qualidade ou não) 
            double rating) //   valor da avaliação média da receita (pode ser calculado com base nas avaliações feitas pelos usuários)
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Name = name; // atribui o valor do parâmetro name à propriedade Name    
            PreparationMethod = preparationMethod; // atribui o valor do parâmetro preparationMethod à propriedade PreparationMethod    
            PreparationTime = preparationTime; // atribui o valor do parâmetro preparationTime à propriedade PreparationTime    
            User = user; // atribui o valor do parâmetro user à propriedade User    
            Difficulty = difficulty; // atribui o valor do parâmetro difficulty à propriedade Difficulty    
            Category = category; // atribui o valor do parâmetro category à propriedade Category    
            Approved = approved; // atribui o valor do parâmetro approved à propriedade Approved    
            Rating = rating; // atribui o valor do parâmetro rating à propriedade Rating    
        }

        public Recipe( //   construtor com parâmetros
            int id, //  número inteiro que leva o id da receita
            string name, // nome da receita criada pelo usuário 
            List<RecipeIngredients> recipeIngredients, // lista de ingredientes utilizados na receita (associação com a classe RecipeIngredients, que representa a relação entre receita e ingrediente)
            List<Comment> comments) //  lista de comentários feitos pelos usuários na receita (associação com a classe Comment)
        {
            Id = id; // atribui o valor do parâmetro id à propriedade Id
            Name = name; // atribui o valor do parâmetro name à propriedade Name    
            RecipeIngredients = recipeIngredients; // atribui o valor do parâmetro recipeIngredients à propriedade RecipeIngredients    
            Comments = comments; // atribui o valor do parâmetro comments à propriedade Comments    
        }
    }
}