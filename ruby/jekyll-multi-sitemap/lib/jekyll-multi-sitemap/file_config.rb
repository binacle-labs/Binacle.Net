# frozen_string_literal: true

module Jekyll
  module MultiSitemap
    class FileConfig
      attr_reader :name, :include, :where

      def initialize(raw, base_path)
        raise Error, "each entry in sitemaps files needs a name: #{raw.inspect}" unless raw.is_a?(Hash) && raw['name']

        @name = raw['name'].to_s
        @include = Array(raw['include']).map(&:to_s)
        raise Error, "sitemaps file #{@name} needs an include list" if @include.empty?

        @where = raw['where'].is_a?(Hash) ? raw['where'] : {}
        @base_path = base_path
      end

      def filename
        @name.end_with?('.xml') ? @name : "#{@name}.xml"
      end

      def dir
        Urls.leading_slash(@base_path)
      end

      def path
        File.join(dir, filename)
      end
    end
  end
end
